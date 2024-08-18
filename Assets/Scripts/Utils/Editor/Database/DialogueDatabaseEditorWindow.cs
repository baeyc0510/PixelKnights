/*
 * Class: DialogueDatabaseEditorWindow
 * Author: Yuchan Bae
 * Created: 2024년 8월 15일 목요일
 * Description: (Write DESCRIPTION)
 */

using Database;
using DialogueSystem;
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Utils.Editor.Database
{
    public class DialogueDatabaseEditorWindow : EditorWindow
    {
        private DialogueDatabase dialogueDatabase;
        private Vector2 tableScrollPos;
        private Vector2 dialogueEditorScrollPos;
        private int selectedRowIndex = -1;
        private DialogueData selectedData;
        private SortableTable sortableTable = new SortableTable();
        
        [MenuItem("Window/Database Editor/Dialogue Database Editor")]
        public static void ShowWindow()
        {
            GetWindow<DialogueDatabaseEditorWindow>("Dialogue Database Editor");
        }

        void OnGUI()
        {
            if (dialogueDatabase == null)
            {
                dialogueDatabase = DatabaseLoader<DialogueDatabase>.GetOrCreateDatabase();
            }
            
            if (dialogueDatabase != null)
            {
                EditorGUILayout.Space();

                // 전체 레이아웃을 두 개의 영역으로 나눔
                EditorGUILayout.BeginHorizontal();

                EditorGUILayout.BeginVertical(GUILayout.Width(position.width / 3));

                dialogueDatabase.DialogueUIPrefab = (GameObject)EditorGUILayout.ObjectField("Dialogue UI Prefab", dialogueDatabase.DialogueUIPrefab, typeof(GameObject), false);
                
                List<DialogueData> dialogues = dialogueDatabase.Dialogues;

                EditorGUILayout.LabelField("Dialogues", EditorStyles.boldLabel);
                tableScrollPos = EditorGUILayout.BeginScrollView(tableScrollPos);

                // 테이블 헤더
                EditorGUILayout.BeginHorizontal();
                
                // 테이블 헤더 및 정렬
                string[] headers = new string[] { "ID", "Dialogue Name" };
                var sortSelectors = new Dictionary<string, Func<DialogueData, object>>
                {
                    { "ID", dialogue => dialogue.DialogueId },
                    { "Dialogue Name", dialogue => dialogue.DialogueName }
                };
                sortableTable.DisplaySortableTableHeader(headers, dialogues, sortSelectors, new float[] { 50, 150 }, () =>
                {
                    // 정렬 후 데이터베이스 상태 변경
                    EditorUtility.SetDirty(dialogueDatabase);
                });
                
                EditorGUILayout.EndHorizontal();

                for (int i = 0; i < dialogues.Count; i++)
                {
                    var dialogueData = dialogues[i];

                    EditorGUILayout.BeginHorizontal();

                    if (GUILayout.Button(dialogueData.DialogueId.ToString(), GUILayout.MaxWidth(50)))
                    {
                        selectedRowIndex = i;
                        selectedData = dialogueData;
                        GUI.FocusControl("");
                        EditorUtility.SetDirty(dialogueDatabase);
                    }

                    EditorGUILayout.LabelField(dialogueData.DialogueName, GUILayout.MaxWidth(150));

                    GUILayout.FlexibleSpace();

                    if (GUILayout.Button("Delete", GUILayout.Width(60)))
                    {
                        dialogues.RemoveAt(i);
                        if (selectedRowIndex == i)
                        {
                            selectedRowIndex = -1;
                            selectedData = null;
                            GUI.FocusControl("");
                        }
                        EditorGUILayout.EndHorizontal();
                        break;
                    }

                    EditorGUILayout.EndHorizontal();
                }

                EditorGUILayout.EndScrollView();

                if (GUILayout.Button("Add New Dialogue", GUILayout.Height(25)))
                {
                    var newDialogue = new DialogueData();
                    dialogues.Add(newDialogue);

                    selectedRowIndex = dialogues.Count - 1;
                    selectedData = newDialogue;
                    EditorUtility.SetDirty(dialogueDatabase);
                }

                EditorGUILayout.EndVertical();

                EditorGUILayout.BeginVertical(GUILayout.Width(2 * position.width / 3));

                if (selectedData == null)
                {
                    EditorUtilityHelper.DrawSelectIdInstruction();
                }
                
                if (selectedData != null)
                {
                    EditorGUILayout.LabelField($"Edit Dialogue {selectedData.DialogueName}", EditorStyles.boldLabel);
                    dialogueEditorScrollPos = EditorGUILayout.BeginScrollView(dialogueEditorScrollPos);

                    // 선택된 DialogueData의 필드를 편집할 수 있는 영역
                    EditorUtilityHelper.SetPrivateField("_dialogueName", EditorGUILayout.TextField("Dialogue Name", selectedData.DialogueName), selectedData);
                    EditorUtilityHelper.SetPrivateField("_dialogueId", EditorGUILayout.IntField("ID", selectedData.DialogueId), selectedData);
                    // 리스트 필드 처리
                    EditorUtilityHelper.DisplayListField<Dialogue>(selectedData, "_dialogues", "Dialogues");

                    EditorGUILayout.EndScrollView();
                }

                if (selectedRowIndex!= -1 && GUILayout.Button("Save", GUILayout.Height(25)))
                {
                    EditorUtility.SetDirty(dialogueDatabase);
                    DatabaseLoader<DialogueDatabase>.SaveToJson();
                }
                EditorGUILayout.EndVertical();
                // 수평 레이아웃 끝
                EditorGUILayout.EndHorizontal();
            }
            else
            {
                EditorGUILayout.LabelField("Select a Dialogue Database to edit.");
            }
        }
    }
}
