/*
 * Class: EditorUtilityHelper
 * Author: Yuchan Bae
 * Created: 2024년 8월 15일 목요일
 * Description: (Write DESCRIPTION)
 */

using AbilitySystem;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using File = UnityEngine.Windows.File;
using Object = UnityEngine.Object;

namespace Utils.Editor.Database
{
    public static class EditorUtilityHelper
    { 
        // // 필드 편집을 위한 함수
        // public static void DisplaySelectedItemEditor<T>(T selectedItem, ScriptableObject database, Dictionary<string, Action<T>> fieldEditors)
        // {
        //     if (selectedItem == null)
        //     {
        //         EditorGUILayout.LabelField("Select an item to edit.");
        //         return;
        //     }
        //
        //     EditorGUILayout.LabelField("Edit Item", EditorStyles.boldLabel);
        //
        //     foreach (var editor in fieldEditors)
        //     {
        //         editor.Value.Invoke(selectedItem);
        //     }
        //
        //     if (GUI.changed && database != null)
        //     {
        //         EditorUtility.SetDirty(database);
        //     }
        // }

        // 리스트 필드 편집을 위한 함수
        public static void DisplayListField<T>(object selectedItem, string fieldName, string displayName)
        {
            FieldInfo fieldInfo = selectedItem.GetType().GetField(fieldName,BindingFlags.NonPublic | BindingFlags.Instance|BindingFlags.Public);
            if (fieldInfo != null)
            {
                List<T> list = fieldInfo.GetValue(selectedItem) as List<T>;

                if (list == null)
                {
                    list = new List<T>();
                }
                {
                    EditorGUILayout.LabelField(displayName, EditorStyles.boldLabel);
                    int removeIndex = -1;
                    string typeName = typeof(T).Name;

                    Color originalColor = GUI.backgroundColor;
                    for (int i = 0; i < list.Count; i++)
                    {
                        EditorGUILayout.BeginVertical("box");

                        // 각 리스트 요소를 위한 UI 표시
                        list[i] = DisplayCustomType(list[i]);

                        GUI.backgroundColor = new Color(1.0f, 0.1f, 0.1f, 1.0f);
                        if (GUILayout.Button($"Remove {typeName}"))
                        {
                            removeIndex = i;
                        }
                        GUI.backgroundColor = originalColor; // 원래 색상으로 복원

                        EditorGUILayout.EndVertical();
                        EditorGUILayout.Space();
                    }

                    // 요소 제거
                    if (removeIndex >= 0)
                    {
                        list.RemoveAt(removeIndex);
                    }

                    // 요소 추가 버튼
                    GUI.backgroundColor = new Color(0.4f, 1.0f, 0.4f, 1.0f);
                    Type objType = typeof(T);
                    typeName = objType == typeof(int) ? "Integer" : typeName;
                    
                    if (GUILayout.Button($"Add {typeName}"))
                    {
                        if (typeof(ScriptableObject).IsAssignableFrom(objType))
                        {
                            T instance = (T)(object)ScriptableObject.CreateInstance(objType);
                            list.Add(instance);
                        }
                        else if (typeof(AudioClip).IsAssignableFrom(objType))
                        {
                            AudioClip newClip = AudioClip.Create("NewClip", 44100 * 2, 1, 44100, false);
                            list.Add((T)(object)newClip);
                        }
                        else
                        {
                            list.Add(Activator.CreateInstance<T>()); // 새로운 요소 추가    
                        }
                    }
                    GUI.backgroundColor = originalColor;

                    // 리스트를 다시 설정
                    fieldInfo.SetValue(selectedItem, list);
                }
            }
            else
            {
                Debug.LogError($"Field {fieldName} not found in {selectedItem.GetType()}");
            }
        }

        // 커스텀 타입을 처리하는 함수
        public static T DisplayCustomType<T>(T element)
        {
            if (element == null)
            {
                return element;
            }

            Type elementType = element.GetType();
            
            if (typeof(ScriptableObject).IsAssignableFrom(elementType) || typeof(AudioClip).IsAssignableFrom(elementType))
            {
                element = (T)(object)EditorGUILayout.ObjectField(ObjectNames.NicifyVariableName(elementType.Name), (UnityEngine.Object)(object)element, elementType, false);
            }
            else
            {
                foreach (var field in elementType.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                {
                    object fieldValue = field.GetValue(element);
                    Type fieldType = field.FieldType;
                    
                    if (fieldType == typeof(int))
                    {
                        fieldValue = EditorGUILayout.IntField(ObjectNames.NicifyVariableName(field.Name), (int)fieldValue);
                    }
                    else if (fieldType == typeof(float))
                    {
                        fieldValue = EditorGUILayout.FloatField(ObjectNames.NicifyVariableName(field.Name), (float)fieldValue);
                    }
                    else if (fieldType == typeof(string))
                    {
                        fieldValue = EditorGUILayout.TextField(ObjectNames.NicifyVariableName(field.Name), (string)fieldValue);
                    }
                    else if (fieldType.IsEnum)
                    {
                        fieldValue = EditorGUILayout.EnumPopup(ObjectNames.NicifyVariableName(field.Name), (Enum)fieldValue);
                    }
                    else if (fieldType == typeof(bool))
                    {
                        fieldValue = EditorGUILayout.Toggle(ObjectNames.NicifyVariableName(field.Name), (bool)fieldValue);
                    }
                    else if (typeof(UnityEngine.Object).IsAssignableFrom(fieldType))
                    {
                        fieldValue = EditorGUILayout.ObjectField(ObjectNames.NicifyVariableName(field.Name), (UnityEngine.Object)fieldValue, fieldType, false);
                    }
                    else if (fieldType.IsGenericType && fieldType.GetGenericTypeDefinition() == typeof(List<>))
                    {
                        // 리스트 타입 처리
                        EditorGUILayout.LabelField(ObjectNames.NicifyVariableName(field.Name), EditorStyles.boldLabel);
                        DisplayListFieldForCustomType(fieldValue as IList, fieldType.GetGenericArguments()[0]);
                    }
                    else if (fieldType.IsClass || (fieldType.IsValueType && !fieldType.IsPrimitive))
                    {
                        EditorGUILayout.LabelField(ObjectNames.NicifyVariableName(field.Name), EditorStyles.boldLabel);
                        EditorGUI.indentLevel++;
                        fieldValue = DisplayCustomType(fieldValue);
                        EditorGUI.indentLevel--;
                    }

                    // 필드 값 설정
                    field.SetValue(element, fieldValue);
                }
            }
            
            return element;
        }

        // 커스텀 타입의 리스트를 처리하는 함수
        private static void DisplayListFieldForCustomType(IList list, Type elementType)
        {
            if (list == null || elementType == null)
                return;

            int removeIndex = -1;
            string typeName = elementType.Name;

            for (int i = 0; i < list.Count; i++)
            {
                EditorGUILayout.BeginVertical("box");
                // 커스텀 타입 요소의 각 필드 표시
                object element = list[i];
                
                if (typeof(ScriptableObject).IsAssignableFrom(elementType)||typeof(AudioClip).IsAssignableFrom(elementType))
                {
                    list[i] = EditorGUILayout.ObjectField(ObjectNames.NicifyVariableName(typeName), (UnityEngine.Object)element, elementType, false);
                }
                else
                {
                    foreach (var field in elementType.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                    {
                        if (!field.IsPublic && field.GetCustomAttribute<SerializeField>() == null)
                        {
                            continue;
                        }
                        
                        object fieldValue = field.GetValue(element);

                        if (field.FieldType == typeof(int))
                        {
                            fieldValue = EditorGUILayout.IntField(ObjectNames.NicifyVariableName(field.Name), (int)fieldValue);
                        }
                        else if (field.FieldType == typeof(float))
                        {
                            fieldValue = EditorGUILayout.FloatField(ObjectNames.NicifyVariableName(field.Name), (float)fieldValue);
                        }
                        else if (field.FieldType == typeof(string))
                        {
                            fieldValue = EditorGUILayout.TextField(ObjectNames.NicifyVariableName(field.Name), (string)fieldValue);
                        }
                        else if (field.FieldType.IsEnum)
                        {
                            fieldValue = EditorGUILayout.EnumPopup(ObjectNames.NicifyVariableName(field.Name), (Enum)fieldValue);
                        }
                        else if (field.FieldType == typeof(bool))
                        {
                            fieldValue = EditorGUILayout.Toggle(ObjectNames.NicifyVariableName(field.Name), (bool)fieldValue);
                        }
                        else if (typeof(UnityEngine.Object).IsAssignableFrom(field.FieldType))
                        {
                            fieldValue = EditorGUILayout.ObjectField(ObjectNames.NicifyVariableName(field.Name), (UnityEngine.Object)fieldValue, field.FieldType, false);
                        }
                        else if (field.FieldType.IsClass || (field.FieldType.IsValueType && !field.FieldType.IsPrimitive))
                        {
                            EditorGUILayout.LabelField(ObjectNames.NicifyVariableName(field.Name), EditorStyles.boldLabel);
                            EditorGUI.indentLevel++;
                            fieldValue = DisplayCustomType(fieldValue);
                            EditorGUI.indentLevel--;
                        }

                        // 필드 값 설정
                        field.SetValue(element, fieldValue);
                    }

                    list[i] = element;
                }
     

                // 요소 제거 버튼을 오른쪽 끝에 배치
                EditorGUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                Color originalColor = GUI.backgroundColor;
                GUI.backgroundColor = new Color(1.0f, 0.1f, 0.1f, 1.0f);
                if (GUILayout.Button($"Remove {typeName}"))
                {
                    removeIndex = i;
                }
                GUI.backgroundColor = originalColor; // 원래 색상으로 복원
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.EndVertical();
                EditorGUILayout.Space();
            }

            EditorGUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            
            typeName = elementType == typeof(int) ? "Integer" : typeName;
            
            if (GUILayout.Button($"Add {typeName}"))
            {
                if (typeof(ScriptableObject).IsAssignableFrom(elementType))
                {
                    list.Add(ScriptableObject.CreateInstance(elementType));
                }
                else if (typeof(AudioClip).IsAssignableFrom(elementType))
                {
                    AudioClip newClip = AudioClip.Create("NewClip", 44100 * 2, 1, 44100, false);
                    list.Add(newClip);
                }
                else
                {
                    list.Add(Activator.CreateInstance(elementType));    
                }
            }
            EditorGUILayout.EndHorizontal();

            // 요소를 제거
            if (removeIndex >= 0)
            {
                list.RemoveAt(removeIndex);
            }
        }

        // 필드 값을 설정하는 유틸리티 함수
        public static void SetPrivateField<T>(string fieldName, T value, object target)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
            if (field != null)
            {
                field.SetValue(target, value);
            }
            else
            {
                Debug.LogError($"Field {fieldName} not found in {target.GetType()}");
            }
        }

        public static void DrawSelectIdInstruction()
        {   
            GUILayout.FlexibleSpace();
            EditorGUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontStyle = FontStyle.Bold;
            style.fontSize = 30;
            style.fixedHeight = 0;
            style.fixedWidth = 0;
            EditorGUILayout.LabelField("Select ID to Edit ",style,GUILayout.Height(40),GUILayout.Width(300));
            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();
            GUILayout.FlexibleSpace();
        }
        
        
        private static void CreateEmptyWavFile(string path)
        {
            // 빈 WAV 파일 생성 로직 (일반적으로 유효한 WAV 헤더 작성 필요)
            byte[] wavHeader = new byte[44]; // 44바이트의 빈 WAV 헤더
            File.WriteAllBytes(path, wavHeader);
            AssetDatabase.ImportAsset(path);
        }
        
        
    }
    
}
