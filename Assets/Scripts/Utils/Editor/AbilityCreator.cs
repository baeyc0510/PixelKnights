/*
 * Class: AbilityCreator
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: 어빌리티 프리팹 생성을 위한 커스텀 에디터 클래스
 */
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Utils.Editor
{
    [CustomEditor(typeof(AbilityCreatorBase))]
    public class AbilityCreator : UnityEditor.Editor
    {
        private SerializedProperty abilityNameProp;
        private SerializedProperty abilityIconProp;
        private List<Type> types;
        private List<string> typeNames;
        private List<string> simpleTypeNames;
        private void OnEnable()
        {
            abilityNameProp = serializedObject.FindProperty("AbilityName");
            abilityIconProp  =  serializedObject.FindProperty("AbilityIcon");
            // MonoBehaviour를 상속받는 모든 클래스를 찾습니다.
            types = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(assembly => assembly.GetTypes())
                .Where(t => t.IsSubclassOf(typeof(AbilityBase)) && !t.IsAbstract)
                .ToList();
            typeNames = types.Select(t => t.FullName).ToList();
            simpleTypeNames = types.Select(t => t.Name).ToList();
        }
        
        public override void OnInspectorGUI()
        {
            AbilityCreatorBase script = (AbilityCreatorBase)target;
            
            // 드롭다운 목록 생성
            int currentIndex = Math.Max(typeNames.IndexOf(script.ParentClass), 0);
            int selectedIndex = EditorGUILayout.Popup("Parent Class", currentIndex, simpleTypeNames.ToArray());

            // 선택된 타입의 이름을 저장
            script.ParentClass = typeNames[selectedIndex];
            
            EditorGUILayout.PropertyField(abilityNameProp);
            EditorGUILayout.PropertyField(abilityIconProp);
            
            string abilityName = abilityNameProp.stringValue;
            Sprite abilityIcon = abilityIconProp.objectReferenceValue as Sprite;
            
            if (GUI.changed)
            {
                EditorUtility.SetDirty(target);
            }
            
            if (GUILayout.Button("Create"))
            {
                CreateAbilityPrefab(script.ParentClass,abilityName,abilityIcon);
            }
        }
        private void CreateAbilityPrefab(string abilityTypeName, string assetName, Sprite icon)
        {
            Type abilityType = Type.GetType(abilityTypeName+", Assembly-CSharp");
            
            if (abilityType == null)
            {
                return;
            }
            
            // 새 게임 오브젝트 생성
            GameObject gameObject = new GameObject("CustomPrefab");
            // 어빌리티 컴포넌트 추가
            gameObject.AddComponent(abilityType);
            // 컴포넌트 필드 수정
            AbilityBase abilityBase = gameObject.GetComponent<AbilityBase>();
            abilityBase.icon = icon;
            
            // 태그 지정
            gameObject.tag = "Ability";
            
            string path = Path.GetDirectoryName(AssetDatabase.GetAssetPath(Selection.activeObject))+$"/{assetName}.prefab";
            PrefabUtility.SaveAsPrefabAsset(gameObject, path);
        
            // 원본 게임 오브젝트 삭제
            DestroyImmediate(gameObject);
        }
    }
}
