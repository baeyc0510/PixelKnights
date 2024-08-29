/*
 * Class: GameplayTagDrawer
 * Author: Yuchan Bae
 * Created: 2024년 8월 28일 수요일
 * Description: (Write DESCRIPTION)
 */

using UnityEditor;
using UnityEngine;

namespace GameplayTagSystem.Editor
{
    [CustomPropertyDrawer(typeof(GameplayTag))]
    public class GameplayTagDrawer : PropertyDrawer
    {
        private static string[] _tagOptions;
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (_tagOptions == null)
            {
                _tagOptions = GameplayTagManager.GetLiteralTagsArray();
            }

            EditorGUILayout.BeginHorizontal();
            if (property.displayName != "Gameplay Tag")
            {
                EditorGUILayout.LabelField(property.displayName);    
            }
            DrawTagDropdown(property);
            EditorGUILayout.EndHorizontal();
        }
        
        private void DrawTagDropdown(SerializedProperty property)
        {
            var tagProperty = property.FindPropertyRelative("_literalTag");
            int selectedIndex = System.Array.IndexOf(_tagOptions, tagProperty.stringValue);

            // Display the dropdown with the current string value selected
            int newIndex = EditorGUILayout.Popup(selectedIndex, _tagOptions);

            if (newIndex >= 0 && newIndex != selectedIndex)
            {
                string selectedTag = _tagOptions[newIndex];
                tagProperty.stringValue = selectedTag;
                EditorUtility.SetDirty(property.serializedObject.targetObject);
            }
        }
    }
}