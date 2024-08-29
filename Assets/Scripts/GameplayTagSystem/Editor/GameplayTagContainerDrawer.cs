using UnityEngine;
using UnityEditor;
using System;
using System.Collections;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;

namespace GameplayTagSystem.Editor
{
    [CustomPropertyDrawer(typeof(GameplayTagContainer))]
    public class GameplayTagContainerDrawer : PropertyDrawer
    {
        private int _selectedTagIndex = -1;
        private bool _isFoldout = true;

        private SerializedProperty _serializedTagsProperty;
        // 캐싱된 FieldInfo와 serializedTags 참조
        private FieldInfo _serializedTagsField;
        private List<GameplayTag> _cachedSerializedTags;
        
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            GameplayTagContainer container = GetTargetObjectOfProperty(property) as GameplayTagContainer;

            if (container == null) return;

            if (_serializedTagsProperty == null)
            {
                _serializedTagsProperty = property.FindPropertyRelative("_serializedTags");
            }
            
            // 필드 캐싱 및 리스트 참조 캐싱
            if (_serializedTagsField == null)
            {
                _serializedTagsField = typeof(GameplayTagContainer).GetField("_serializedTags", BindingFlags.NonPublic | BindingFlags.Instance);
            }

            if (_cachedSerializedTags == null)
            {
                _cachedSerializedTags = _serializedTagsField.GetValue(container) as List<GameplayTag>;
            }

            EditorGUILayout.BeginHorizontal();
            DrawFoldout();
            DrawTagDropdown(container);
            EditorGUILayout.EndHorizontal();

            if (_isFoldout)
            {
                DrawCurrentTags();
            }

            SaveProperty(property);
        }

        private void DrawTagDropdown(GameplayTagContainer container)
        {
            var tagOptions = GameplayTagManager.GetLiteralTagsArray();
            int newSelectedIndex = EditorGUILayout.Popup("", _selectedTagIndex, tagOptions);

            if (newSelectedIndex != _selectedTagIndex && newSelectedIndex >= 0)
            {
                _selectedTagIndex = newSelectedIndex;
                string selectedTag = tagOptions[_selectedTagIndex];
                GameplayTag newTag = new GameplayTag(selectedTag);
                
                if (!_cachedSerializedTags.Contains(newTag))
                {
                    _cachedSerializedTags.Add(newTag);
                    _cachedSerializedTags.Sort((tag1, tag2) => tag1.ToString().CompareTo(tag2.ToString()));
                }

                _selectedTagIndex = -1;
            }
        }

        private void DrawFoldout()
        {
            _isFoldout = EditorGUILayout.Foldout(_isFoldout, fieldInfo.Name, true);
        }

        private void DrawCurrentTags()
        {
            GUILayout.BeginVertical("box");

            int count = _cachedSerializedTags.Count; // 미리 카운트를 저장
            for (int i = 0; i < count; i++)
            {
                // 요소가 제거되면, 인덱스를 감소시키고 카운트도 다시 계산
                if (DrawTagWithRemoveButton(i))
                {
                    i--;
                    count--;
                }
            }

            GUILayout.EndVertical();
        }

        private bool DrawTagWithRemoveButton(int index)
        {
            GameplayTag tagToDraw = _cachedSerializedTags[index];
            if (!GameplayTagManager.IsValidTag(tagToDraw))
            {
                Debug.LogError($"{tagToDraw} is not valid tag!");
            }
         
            bool removed = false;
            
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(tagToDraw.ToString());
            GUIStyle centeredButtonStyle = new GUIStyle(GUI.skin.button);
            centeredButtonStyle.alignment = TextAnchor.MiddleCenter; // 텍스트 가운데 정렬
            if (GUILayout.Button("✕", centeredButtonStyle,GUILayout.Width(20)))
            {
                // 인덱스를 사용해 리스트에서 제거
                _cachedSerializedTags.RemoveAt(index);
                removed = true;
            }
            EditorGUILayout.EndHorizontal();

            return removed;
        }

        private void SaveProperty(SerializedProperty property)
        {
            // 변경 사항을 직렬화하여 저장
            _serializedTagsProperty.arraySize = _cachedSerializedTags.Count;
            for (int i = 0; i < _cachedSerializedTags.Count; i++)
            {
                _serializedTagsProperty.GetArrayElementAtIndex(i).FindPropertyRelative("_literalTag").stringValue =
                    _cachedSerializedTags[i].LiteralTag;
            }
            EditorUtility.SetDirty(property.serializedObject.targetObject);
        }
        
        private object GetTargetObjectOfProperty(SerializedProperty property)
        {
            // Start with the root object, which is the target of the SerializedProperty
            object obj = property.serializedObject.targetObject;

            // Split the property path into its components
            string[] fieldNames = property.propertyPath.Split('.');

            foreach (var fieldName in fieldNames)
            {
                // Use reflection to get the FieldInfo for the current field
                FieldInfo field = obj.GetType().GetField(fieldName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (field == null)
                {
                    return null; // Field does not exist, return null
                }

                // Move to the next nested object
                obj = field.GetValue(obj);
            }

            return obj;
        }
    }
}
