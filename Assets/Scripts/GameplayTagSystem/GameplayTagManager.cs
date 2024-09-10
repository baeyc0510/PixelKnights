/*
 * Class: GameplayTagManager
 * Author: Yuchan Bae
 * Created: 2024년 8월 25일 일요일
 * Description: (Write DESCRIPTION)
 */

using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Utils;

namespace GameplayTagSystem
{
    public class GameplayTagManager
    {
        private const string _configFilePath = "Assets/Configures/GameplayTagList.txt"; // 태그가 저장된 텍스트 파일 경로
        // C# 클래스 파일의 경로와 이름
        private const string _defineFilePath = "Assets/Scripts/GameplayTagSystem/GameplayTags.cs";
        private HashSet<string> _literalTags = new HashSet<string>(); // 실제 태그 목록
        private Dictionary<GameplayTag, GameplayTagFigure> _gameplayTagFigures = new Dictionary<GameplayTag, GameplayTagFigure>();
        private string[] _cachedLiteralArray = new string[]{};
        
        // Singleton
        private static GameplayTagManager _instance;
        public static GameplayTagManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new GameplayTagManager();
                    _instance.Init();
                }
                
                return _instance;
            }
        }
        private GameplayTagManager() { }
        
        private void Init()
        {
            LoadLiteralTags();  // 파일에서 태그 목록 로드
            ProcessLiteralTags();  // 태그 목록 정리 및 부모 태그 생성
            InitGameplayTagFigures(); // GameplayTagDef 생성 및 초기화
        }
        
        /// <summary>
        /// 태그 데이터를 초기화하고 정리
        /// 파일에서 태그 목록을 로드하고, 태그들을 처리한 후 태그 목록 정리
        /// </summary>
        public static void Initialize()
        {
            Instance.Init();
        }

        public static bool IsValidTag(GameplayTag gameplayTag)
        {
            return Instance._literalTags.Contains(gameplayTag.ToString());
        }
        
        /// <summary>
        /// 새로운 태그 목록으로 기존 태그 목록 업데이트, 저장 후 초기화
        /// </summary>
        public static void UpdateLiteralTags(HashSet<string> newLiteralTags)
        {
#if UNITY_EDITOR
            Instance._literalTags = new HashSet<string>(newLiteralTags);
            Instance.SaveLiteralTags();  // 태그 목록을 파일에 저장
            Initialize();
#endif
        }

        /// <summary>
        /// 문자열 태그 목록 반환
        /// </summary>
        public static HashSet<string> GetLiteralTags()
        {
            return new HashSet<string>(Instance._literalTags);
        }
        
        /// <summary>
        /// 문자열 태그 목록을 배열로 반환
        /// </summary>
        public static string[] GetLiteralTagsArray()
        {
            if (Instance._cachedLiteralArray.Length != Instance._literalTags.Count)
            {
                Instance._cachedLiteralArray = Instance._literalTags.ToArray();
            }

            return Instance._cachedLiteralArray;
        }
        
        /// <summary>
        /// 특정 태그의 부모 문자열 태그 목록 반환
        /// </summary>
        public static HashSet<string> GetParentLiteralTags(string literalTag)
        {
            var parents = new HashSet<string>();
            if (string.IsNullOrEmpty(literalTag))
            {
                return parents;
            }
            
            var parts = literalTag.Split('.');
            string currentTag = "";

            for (int i = 0; i < parts.Length - 1; i++)
            {
                currentTag = i == 0 ? parts[i] : currentTag + "." + parts[i];
                parents.Add(currentTag);
            }

            return parents;
        }

        /// <summary>
        /// 특정 태그의 부모 태그 목록 반환
        /// </summary>
        public static HashSet<GameplayTag> GetParentTags(GameplayTag gameplayTag)
        {
            var parents = new HashSet<GameplayTag>();
            var literalTags = GetParentLiteralTags(gameplayTag.LiteralTag);
            foreach (var literal in literalTags)
            {
                parents.Add(new GameplayTag(literal));
            }

            return parents;
        }

        /// <summary>
        /// 자신과 부모 태그가 포함된 집합을 반환
        /// </summary>
        public static HashSet<GameplayTag> GetGroup(GameplayTag gameplayTag)
        {
            if (Instance._gameplayTagFigures.TryGetValue(gameplayTag, out var figure))
            {
                return new HashSet<GameplayTag>(figure.Group);
            }

            return new HashSet<GameplayTag>();
        }

        /// <summary>
        /// A가 B와 매치되는가? (A가 B에 속하거나 같은가?)
        /// </summary>
        public static bool MatchesTag(GameplayTag subject, GameplayTag tagToCheck)
        {
            if (Instance._gameplayTagFigures.TryGetValue(subject, out var figure))
            {
                return figure.Group.Contains(tagToCheck);
            }
            
            Debug.LogError($"Invalid tag. Literal name: {subject.LiteralTag}");
            return false;
        }

        // 파일에서 태그 목록 로드
        // 파일에서 태그 목록 로드
        private void LoadLiteralTags()
        {
            _literalTags.Clear();

            // 파일에서 태그 목록을 읽음
            string[] lines = FileUtils.ReadAllLines(_configFilePath);
            foreach (var line in lines)
            {
                _literalTags.Add(line.Trim());
            }
        }

        // 태그 목록 정리, 각 태그의 부모 태그 생성
        private void ProcessLiteralTags()
        {
            HashSet<string> processedTags = new HashSet<string>();

            foreach (var literalTag in _literalTags)
            {
                // 부모 태그들을 추가
                var parentTags = GetParentLiteralTags(literalTag);
                processedTags.UnionWith(parentTags);
                // 현재 태그도 추가
                processedTags.Add(literalTag); 
            }

            _literalTags = processedTags;  // 처리된 태그 목록으로 교체
        }

        // 문자열 태그를 GameplayTagFigure로 변환하여 저장
        private void InitGameplayTagFigures()
        {
            _gameplayTagFigures.Clear();

            List<GameplayTag> tags = new List<GameplayTag>();
            foreach (var literal in _literalTags)
            {
                var tag = new GameplayTag(literal);
                var def = new GameplayTagFigure(tag);
                tags.Add(tag);
                _gameplayTagFigures[tag] = def;
            }

            foreach (var tag in tags)
            {
                var currentFigure = GetFigure(tag);
                foreach (var member in currentFigure.Group)
                {
                    if (member == tag || !tags.Contains(member))
                    {
                        continue;
                    }
                    GetFigure(member).Childs.Add(tag);
                }
            }
        }

        internal static GameplayTagFigure GetFigure(GameplayTag tag)
        {
            return Instance._gameplayTagFigures.GetValueOrDefault(tag, new GameplayTagFigure(tag));
        }
        
        // 태그 목록을 파일에 저장
        private void SaveLiteralTags()
        {
            List<string> sortedTags = _literalTags.OrderBy(t => t).ToList();
            FileUtils.WriteAllLines(_configFilePath, sortedTags);
            GenerateDefines(sortedTags);
        }
        
        private void GenerateDefines(List<string> tags)
        {
#if UNITY_EDITOR
            // 파일이 존재하지 않으면 생성
            FileUtils.CreateFileIfNotExists(_defineFilePath);

            // 클래스 파일의 내용을 문자열로 구성
            string fileContent = @"//Generated GameplayTag Defines
namespace GameplayTagSystem
{ 
    public static class GameplayTags
    {
";

            foreach (string tag in tags)
            {
                // 태그 이름에서 .을 _로 대체
                string fieldName = tag.Replace('.', '_');

                // 필드 선언
                fileContent += $"        public static GameplayTag {fieldName} = new GameplayTag(\"{tag}\");\n";
            }

            fileContent += @"
    }
}";
            
            FileUtils.WriteAllText(_defineFilePath, fileContent);

            // 파일 생성 후 에디터에서 갱신
            AssetDatabase.Refresh();
            
#endif
        }
    }
}
