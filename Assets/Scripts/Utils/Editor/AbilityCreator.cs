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
using AbilitySystem;
using AbilitySystem.Ability;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;
using Utils.GameplayTags;

namespace Utils.Editor
{
    [CustomEditor(typeof(AbilityCreatorBase))]
    public class AbilityCreator : UnityEditor.Editor
    {
        private SerializedProperty abilityNameProp;
        private SerializedProperty abilityIconProp;
        private SerializedProperty abilityDescriptionProp;
        private SerializedProperty abilityTypeProp;
        private SerializedProperty abilityTagsProp;
        private SerializedProperty abilityBlockTagsProp;
        private SerializedProperty abilityCancelTagsProp;
        private SerializedProperty abilityIntancingPolicyProp;
        private List<Type> types;
        private List<string> typeNames;
        private List<string> simpleTypeNames;
        private void OnEnable()
        {
            abilityNameProp = serializedObject.FindProperty("AbilityName");
            abilityIconProp  =  serializedObject.FindProperty("AbilityIcon");
            abilityDescriptionProp  =  serializedObject.FindProperty("AbilityDescription");
            abilityTypeProp  =  serializedObject.FindProperty("AbilityType");
            abilityTagsProp  =  serializedObject.FindProperty("AbilityTags");
            abilityBlockTagsProp  =  serializedObject.FindProperty("BlockAbilityTags");
            abilityCancelTagsProp  =  serializedObject.FindProperty("CancelAbilityTags");
            abilityIntancingPolicyProp  =  serializedObject.FindProperty("InstancingPolicy");
            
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
            EditorGUILayout.PropertyField(abilityDescriptionProp);
            EditorGUILayout.PropertyField(abilityTypeProp);
            EditorGUILayout.PropertyField(abilityTagsProp);
            EditorGUILayout.PropertyField(abilityBlockTagsProp);
            EditorGUILayout.PropertyField(abilityCancelTagsProp);
            EditorGUILayout.PropertyField(abilityIntancingPolicyProp);
            
            string abilityName = abilityNameProp.stringValue;
            
            if (GUI.changed)
            {
                EditorUtility.SetDirty(target);
            }
            
            if (GUILayout.Button("Create"))
            {
                CreateAbilityPrefab(script.ParentClass,abilityName);
            }
        }
        private void CreateAbilityPrefab(string abilityTypeName, string abilityName)
        {
            Type abilityType = Type.GetType(abilityTypeName+", Assembly-CSharp");
            
            if (abilityType == null)
            {
                return;
            }
            
            Sprite abilityIcon = abilityIconProp.objectReferenceValue as Sprite;
            string description = abilityDescriptionProp.stringValue;
            EAbilityActivationType activationType = (EAbilityActivationType)abilityTypeProp.enumValueIndex;
            GameplayTagContainer abilityTags = abilityTagsProp.boxedValue as GameplayTagContainer;
            GameplayTagContainer blockTags = abilityBlockTagsProp.boxedValue as GameplayTagContainer;
            GameplayTagContainer cancelTags = abilityCancelTagsProp.boxedValue as GameplayTagContainer;
            EAbilityInstancingPolicy instancingPolicy = (EAbilityInstancingPolicy)abilityIntancingPolicyProp.enumValueIndex;
            
            // 새 게임 오브젝트 생성
            GameObject gameObject = new GameObject("CustomPrefab");
            // 어빌리티 컴포넌트 추가
            gameObject.AddComponent(abilityType);
            // 컴포넌트 필드 수정
            AbilityBase abilityBase = gameObject.GetComponent<AbilityBase>();
            abilityBase.AbilityName = abilityName;
            abilityBase.Icon = abilityIcon;
            abilityBase.AbilityDescription = description;
            abilityBase.AbilityType = activationType;
            abilityBase.AbilityTags = abilityTags;
            abilityBase.BlockAbilityTags = blockTags;
            abilityBase.CancelAbilityTags = cancelTags;
            abilityBase.InstancingPolicy = instancingPolicy;
            // 태그 지정
            gameObject.tag = "Ability";
            
            string path = Path.GetDirectoryName(AssetDatabase.GetAssetPath(Selection.activeObject))+$"/Ability_{abilityName}.prefab";
            PrefabUtility.SaveAsPrefabAsset(gameObject, path);

            var settings = AddressableAssetSettingsDefaultObject.Settings;
            if (settings != null)
            {
                AddressableAssetGroup targetGroup = settings.FindGroup("Ability");
                if (targetGroup == null)
                {
                    targetGroup = settings.CreateGroup("Ability", false, false, false, null, typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
                }
                
                AddressableAssetEntry entry =
                    settings.CreateOrMoveEntry(AssetDatabase.AssetPathToGUID(path), targetGroup);
                entry.address = $"Ability_{abilityName}";
                
                settings.AddLabel("PreLoad",true);
                settings.AddLabel("Ability",true);

                entry.labels.Add("PreLoad");
                entry.labels.Add("Ability");
                
                settings.SetDirty(AddressableAssetSettings.ModificationEvent.EntryMoved, entry, true);
                AssetDatabase.SaveAssets();
            }
            
            // 원본 게임 오브젝트 삭제
            DestroyImmediate(gameObject);
        }
    }
}
