/*
 * Class: ItemDropDatabaseEditorWindow
 * Author: Yuchan Bae
 * Created: 2024년 8월 22일 목요일
 * Description: (Write DESCRIPTION)
 */

using Database;
using DialogueSystem;
using Item;
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Utils.Editor.Database
{
    public class ItemDropDatabaseEditorWindow : EditorWindow
    {
        private ItemDropDatabase database;
        private Vector2 tableScrollPos;
        private Vector2 dialogueEditorScrollPos;
        private int selectedRowIndex = -1;
        private ItemDropTableData selectedData;
        private SortableTable sortableTable = new SortableTable();
        
        [MenuItem("Window/Database Editor/ItemDrop Database Editor")]
        public static void ShowWindow()
        {
            GetWindow<ItemDropDatabaseEditorWindow>("ItemDrop Database Editor");
        }

        void OnGUI()
        {
            if (database == null)
            {
                database = DatabaseLoader<ItemDropDatabase>.GetOrCreateDatabase();
            }
            
            if (database != null)
            {
                EditorGUILayout.Space();

                // 전체 레이아웃을 두 개의 영역으로 나눔
                EditorGUILayout.BeginHorizontal();

                EditorGUILayout.BeginVertical(GUILayout.Width(position.width / 3));
                
                List<ItemDropTableData> dropTables = database.ItemDropTables;

                EditorGUILayout.LabelField("Dialogues", EditorStyles.boldLabel);
                tableScrollPos = EditorGUILayout.BeginScrollView(tableScrollPos);

                // 테이블 헤더
                EditorGUILayout.BeginHorizontal();
                
                // 테이블 헤더 및 정렬
                string[] headers = new string[] { "ID", "Table Name" };
                var sortSelectors = new Dictionary<string, Func<ItemDropTableData, object>>
                {
                    { "ID", dropTable => dropTable.TableId },
                    { "Table Name", dropTable => dropTable.TableName }
                };
                sortableTable.DisplaySortableTableHeader(headers, dropTables, sortSelectors, new float[] { 50, 150 }, () =>
                {
                    // 정렬 후 데이터베이스 상태 변경
                    EditorUtility.SetDirty(database);
                });
                
                EditorGUILayout.EndHorizontal();

                for (int i = 0; i < dropTables.Count; i++)
                {
                    var data = dropTables[i];

                    EditorGUILayout.BeginHorizontal();

                    if (GUILayout.Button(data.TableId.ToString(), GUILayout.Width(50)))
                    {
                        selectedRowIndex = i;
                        selectedData = data;
                        GUI.FocusControl("");
                        EditorUtility.SetDirty(database);
                    }

                    EditorGUILayout.LabelField(data.TableName, GUILayout.Width(150));

                    GUILayout.FlexibleSpace();

                    if (GUILayout.Button("Delete", GUILayout.Width(60)))
                    {
                        dropTables.RemoveAt(i);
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

                if (GUILayout.Button("Add New Table", GUILayout.Height(25)))
                {
                    var newTable = new ItemDropTableData();
                    dropTables.Add(newTable);

                    selectedRowIndex = dropTables.Count - 1;
                    selectedData = newTable;
                    EditorUtility.SetDirty(database);
                }

                EditorGUILayout.EndVertical();

                EditorGUILayout.BeginVertical(GUILayout.Width(2 * position.width / 3));

                if (selectedData == null)
                {
                    EditorUtilityHelper.DrawSelectIdInstruction();
                }
                
                if (selectedData != null)
                {
                    EditorGUILayout.LabelField($"Edit Table {selectedData.TableName}", EditorStyles.boldLabel);
                    dialogueEditorScrollPos = EditorGUILayout.BeginScrollView(dialogueEditorScrollPos);

                    // 선택된 ItemDropTableData의 필드를 편집할 수 있는 영역
                    selectedData.TableId = EditorGUILayout.IntField("ID", selectedData.TableId);
                    selectedData.TableName = EditorGUILayout.TextField("Table Name", selectedData.TableName);
                    selectedData.IndependentTrials = EditorGUILayout.Toggle("IndependentTrials", selectedData.IndependentTrials);
                    // 리스트 필드 처리
                    EditorUtilityHelper.DisplayListField<ItemDropRate>(selectedData, "ItemDropRates", "ItemDropRates");

                    EditorGUILayout.EndScrollView();
                }

                if (selectedRowIndex!= -1 && GUILayout.Button("Save", GUILayout.Height(25)))
                {
                    EditorUtility.SetDirty(database);
                    DatabaseLoader<ItemDropDatabase>.SaveToJson();
                }
                
                EditorGUILayout.EndVertical();
                // 수평 레이아웃 끝
                EditorGUILayout.EndHorizontal();
            }
            else
            {
                EditorGUILayout.LabelField("Select a DropTable to edit.");
            }
        }
    }
}