/*
 * Class: GameplayTagGenerator
 * Author: Yuchan Bae
 * Created: 2024년 4월 3일 수요일
 * Description: GameplayTags 자동 생성을 위한 커스텀 에디터 클래스
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

[CustomEditor(typeof(GameplayTagDatabase))]
public class GameplayTagGenerator : Editor
{
    private SerializedProperty _prop;
    private GameplayTagDatabase _tagGeneratorBase;
    private void OnEnable()
    {
        _prop = serializedObject.FindProperty("Tags");
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        
        if (GUILayout.Button("Apply"))
        {
            // 태그 재정렬
            _tagGeneratorBase = (GameplayTagDatabase)target;
            _tagGeneratorBase.Tags.Sort();
            
            // serializedObject 최신화
            EditorUtility.SetDirty(_tagGeneratorBase);
            serializedObject.Update();
            
            
            List<string> tags = new List<string>();
        
            if (_prop.isArray)
            {
                for (int i = 0; i < _prop.arraySize; ++i)
                {
                    SerializedProperty element = _prop.GetArrayElementAtIndex(i);
                    
                    if (!String.IsNullOrEmpty(element.stringValue))
                    {
                        tags.Add(element.stringValue);
                    }
                    
                }
            }
            
            Generate(tags);
        }
    }

    private void Generate(List<string> input)
    {
        string scriptPath = "Assets/Scripts/Utils/GameplayTags/GameplayTags.cs";
        
        // 고정 텍스트
        string enumInitialContent = @"
public enum EGameplayTag
{
";
        string classInitialContent = @"
namespace Utils.GameplayTags
{
    using System.Collections.Generic;
    public class GameplayTags
    {
        private Dictionary<EGameplayTag, GameplayTag> _enumToTagMap = new Dictionary<EGameplayTag, GameplayTag>();
        
        private static GameplayTags _instance;

        public static GameplayTags Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new GameplayTags();
                    _instance.Init();
                }

                return _instance;
            }
        }
    
        public static GameplayTag FromEnum(EGameplayTag enumValue)
        {
            return Instance._enumToTagMap[enumValue];
        }
";


        HashSet<string> tagNames = new HashSet<string>();
        
        foreach(string original in input)
        {
            string tagName = ParseAndFormatString(original);
            
            // 부모 태그
            string parentTagName = DetachLast(tagName);;

            // 최상위 부모부터 정렬을 위한 리스트
            List<string> parentTags = new List<string>();
  
            while (parentTagName != "EmptyTag")
            {
                parentTags.Add(parentTagName);
                parentTagName = DetachLast(parentTagName);
            }
                      
            // 부모 태그가 tagNames에 없는 경우 추가
            for (int i = parentTags.Count - 1; i >= 0; i--)
            {
                tagNames.Add(parentTags[i]);
            }
            
            tagNames.Add(tagName);
        }
        
        string enumNames = "    None,\n";
        string tagDefs = $"        private GameplayTag _EmptyTag = new GameplayTag();\n        public GameplayTag EmptyTag => Instance._EmptyTag;\n\n";
        string tagsInitializer = "            EmptyTag.Init(EGameplayTag.None,null);\n";
        string enumMapper = "            _enumToTagMap.Add(EGameplayTag.None, EmptyTag);\n";
        
        foreach (string tagName in tagNames)
        {
            string def = $"        private GameplayTag _{tagName} = new GameplayTag();\n        public GameplayTag {tagName} => Instance._{tagName};\n\n";
            // 부모 태그 이름
            string parentName = DetachLast(tagName);
            // 생성자에서 ParentTag를 초기화
            string initializer = $"            {tagName}.Init(EGameplayTag.{tagName},{parentName});\n";

            int enumIndex = -1;
            
            if (Enum.TryParse(tagName, out EGameplayTag enumValue))
            {
                enumIndex = (int)enumValue;
            }
            else
            {
                enumIndex = ++_tagGeneratorBase.LastTagIndex;
            }
            
            enumNames += $"    {tagName} = {enumIndex},\n";
            tagDefs += def;
            tagsInitializer += initializer;
            enumMapper += $"            _enumToTagMap.Add(EGameplayTag.{tagName},{tagName});\n";
        }

        string enumContent = enumInitialContent + enumNames + "}\n";
        string classContent = classInitialContent + tagDefs + @"
        public void Init()
        {
" + enumMapper+ tagsInitializer  + @"
        }
    }
}";
        // 문자열 조합
        string scriptContent =  classContent + enumContent; 
        
        
        StreamWriter writer = new StreamWriter(scriptPath, false);
        writer.WriteLine(scriptContent);
        writer.Close();

        AssetDatabase.ImportAsset(scriptPath); 
    }

    public static string ParseAndFormatString(string input)
    {
        // '.'을 '_'로 변환
        string replaced = input.Replace('.', '_');
        string[] words = replaced.Split('_');

        // 각 단어의 첫 글자를 대문자로, 나머지를 소문자로 변환
        for (int i = 0; i < words.Length; i++)
        {
            if (words[i].Length > 0)
            {
                words[i] = words[i].Substring(0, 1).ToUpper() + words[i].Substring(1);
            }
        }
        
        return string.Join("_", words);
    }

    static string DetachLast(string input)
    {
        string[] parts = input.Split('_');

        if (parts.Length == 1)
        {
            // 최상위 태그라면 부모 태그를 EmptyTag로 설정
            return "EmptyTag";
        }
        else
        {
            return string.Join("_", parts, 0, parts.Length - 1);
        }
    }
}