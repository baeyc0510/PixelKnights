/*
 * Class: QuestDatabaseEditorWindow
 * Author: Yuchan Bae
 * Created: 2024년 8월 15일 목요일
 * Description: (Write DESCRIPTION)
 */

using Database;
using QuestSystem;
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Utils.Editor.Database
{
    public class QuestDatabaseEditorWindow : EditorWindow
    {
        private QuestDatabase questDatabase;
        private Vector2 tableScrollPos;
        private Vector2 dialogueEditorScrollPos;
        private int selectedRowIndex = -1;
        private QuestData selectedData;
        private SortableTable sortableTable = new SortableTable();
        
        [MenuItem("Window/Database Editor/Quest Database Editor")]
        public static void ShowWindow()
        {
            GetWindow<QuestDatabaseEditorWindow>("Quest Database Editor");
        }

        void OnGUI()
        {
            if (questDatabase == null)
            {
                questDatabase = DatabaseLoader<QuestDatabase>.GetOrCreateDatabase();
            }
            
            if (questDatabase != null)
            {
                EditorGUILayout.Space();

                // 전체 레이아웃을 두 개의 영역으로 나눔
                EditorGUILayout.BeginHorizontal();

                EditorGUILayout.BeginVertical(GUILayout.Width(position.width / 2));

                List<QuestData> quests = questDatabase.Quests;

                EditorGUILayout.LabelField("Quests", EditorStyles.boldLabel);
                tableScrollPos = EditorGUILayout.BeginScrollView(tableScrollPos);

                // 테이블 헤더
                EditorGUILayout.BeginHorizontal();
                
                // 테이블 헤더 및 정렬
                string[] headers = new string[] { "ID", "Name", "Description" };
                var sortSelectors = new Dictionary<string, Func<QuestData, object>>
                {
                    { "ID", quest => quest.QuestId },
                    { "Name", quest => quest.QuestName }
                };
                sortableTable.DisplaySortableTableHeader(headers, quests, sortSelectors, new float[] { 50, 150, 300 }, () =>
                {
                    // 정렬 후 데이터베이스 상태 변경
                    EditorUtility.SetDirty(questDatabase);
                });
                
                EditorGUILayout.EndHorizontal();

                for (int i = 0; i < quests.Count; i++)
                {
                    var questData = quests[i];

                    EditorGUILayout.BeginHorizontal();

                    if (GUILayout.Button(questData.QuestId.ToString(), GUILayout.MaxWidth(50)))
                    {
                        selectedRowIndex = i;
                        selectedData = questData;
                        GUI.FocusControl("");
                        EditorUtility.SetDirty(questDatabase);
                    }

                    EditorGUILayout.LabelField(questData.QuestName, GUILayout.MaxWidth(150));
                    EditorGUILayout.LabelField(questData.QuestDescription, GUILayout.MaxWidth(300));

                    GUILayout.FlexibleSpace();

                    if (GUILayout.Button("Delete", GUILayout.Width(60)))
                    {
                        quests.RemoveAt(i);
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

                if (GUILayout.Button("Add New Quest", GUILayout.Height(25)))
                {
                    var newQuest = new QuestData();
                    quests.Add(newQuest);

                    selectedRowIndex = quests.Count - 1;
                    selectedData = newQuest;
                    
                    EditorUtility.SetDirty(questDatabase);
                }

                EditorGUILayout.EndVertical();

                EditorGUILayout.BeginVertical(GUILayout.Width(position.width / 2));

                if (selectedData == null)
                {
                    EditorUtilityHelper.DrawSelectIdInstruction();
                }
                
                if (selectedData != null)
                {
                    EditorGUILayout.LabelField($"Edit Quest {selectedData.QuestName}", EditorStyles.boldLabel);
                    dialogueEditorScrollPos = EditorGUILayout.BeginScrollView(dialogueEditorScrollPos);
                    
                    // 선택된 DialogueData의 필드를 편집할 수 있는 영역
                    EditorUtilityHelper.SetPrivateField("_questId", EditorGUILayout.IntField("Quest ID", selectedData.QuestId), selectedData);
                    EditorUtilityHelper.SetPrivateField("_questName", EditorGUILayout.TextField("Quest Name", selectedData.QuestName), selectedData);
                    EditorUtilityHelper.SetPrivateField("_questDescription", EditorGUILayout.TextField("Description", selectedData.QuestDescription), selectedData);
                    
                    EditorUtilityHelper.DisplayListField<QuestCondition>(selectedData, "_questConditions", "Conditions");
                    EditorUtilityHelper.DisplayListField<QuestRewardItem>(selectedData, "_rewardItems", "Reward Items");
                    
                    EditorUtilityHelper.SetPrivateField("_rewardGold", EditorGUILayout.IntField("Reward Gold", selectedData.RewardGold),selectedData);
                    EditorUtilityHelper.SetPrivateField("_autoCompleteWhenFulfill", EditorGUILayout.Toggle("AutoCompleteWhenFulfill", selectedData.AutoCompleteWhenFulfill), selectedData);
                    
                    EditorUtilityHelper.DisplayListField<int>(selectedData, "_unlockIdsOnComplete", "Ids To Unlock On Complete Quests");

                    EditorGUILayout.EndScrollView();
                }

                if (selectedRowIndex!= -1 && GUILayout.Button("Save", GUILayout.Height(25)))
                {
                    EditorUtility.SetDirty(questDatabase);
                    DatabaseLoader<QuestDatabase>.SaveToJson();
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
