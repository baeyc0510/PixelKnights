using System.Linq;
using UnityEditor;
using UnityEngine.UIElements;
using AbilitySystem;
using UnityEngine;

namespace Utils.Editor
{
    // [CustomPropertyDrawer(typeof(AbilitySpec))]
    // public class AbilitySpecDrawer : PropertyDrawer
    // {
    //     private float _spacing;
    //     private Rect _rect;
    //     private SerializedProperty _nameProperty;
    //     private SerializedProperty _levelProperty;
    //     private string[] _allAbilities;
    //     
    //     public override VisualElement CreatePropertyGUI(SerializedProperty property)
    //     {
    //         _allAbilities = AssetDatabase.FindAssets("t:Prefab")
    //             .Select(guid => AssetDatabase.GUIDToAssetPath(guid))
    //             .Where(path => System.IO.Path.GetFileNameWithoutExtension(path).StartsWith("Ability_"))
    //             .Select(path => System.IO.Path.GetFileNameWithoutExtension(path))
    //             .ToArray();
    //         return base.CreatePropertyGUI(property);
    //     }
    //
    //     public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    //     {
    //         if (_allAbilities == null)
    //         {
    //             _allAbilities = AssetDatabase.FindAssets("t:Prefab")
    //                 .Select(guid => AssetDatabase.GUIDToAssetPath(guid))
    //                 .Where(path => System.IO.Path.GetFileNameWithoutExtension(path).StartsWith("Ability_"))
    //                 .Select(path => System.IO.Path.GetFileNameWithoutExtension(path))
    //                 .ToArray();
    //         }
    //         
    //         _nameProperty = property.FindPropertyRelative("_abilityName");
    //         _levelProperty = property.FindPropertyRelative("AbilityLevel");
    //         _spacing = EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
    //         _rect =  new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
    //         
    //         EditorGUI.BeginProperty(position, label, property);
    //         int currentIndex = Mathf.Max(0, System.Array.IndexOf(_allAbilities, $"Ability_{_nameProperty.stringValue}"));
    //         int selectedIndex = EditorGUI.Popup(position,"Ability", currentIndex, _allAbilities);
    //         
    //         if (selectedIndex >= 0)
    //         {
    //             _nameProperty.stringValue = _allAbilities[selectedIndex].Replace("Ability_","");
    //             _nameProperty.serializedObject.ApplyModifiedProperties();
    //         }
    //
    //         _rect = new Rect(_rect.position.x, _rect.position.y + _spacing, position.width,
    //             EditorGUIUtility.singleLineHeight);
    //         EditorGUI.PropertyField(_rect,_levelProperty );
    //         EditorGUI.EndProperty();
    //     }
    //
    //     public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    //     {
    //         return EditorGUIUtility.singleLineHeight * 2;
    //     }
    // }
}