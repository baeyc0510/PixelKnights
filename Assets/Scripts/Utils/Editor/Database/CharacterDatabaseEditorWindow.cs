using AbilitySystem;
using AbilitySystem.Effect;
using Character;
using Character.NPC;
using Database;
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System;
using System.Reflection;

namespace Utils.Editor.Database
{
    public class CharacterDatabaseEditorWindow : EditorWindow
    {
        private CharacterDatabase characterDatabase;
        private Vector2 tableScrollPos;
        private Vector2 editorScrollPos;
        private int selectedRowIndex = -1;
        private CharacterData selectedData;
        private SortableTable sortableTable = new SortableTable();
        
        [MenuItem("Window/Database Editor/Character Database Editor")]
        public static void ShowWindow()
        {
            GetWindow<CharacterDatabaseEditorWindow>("Character Database Editor");
        }

        void OnGUI()
        {
            if (characterDatabase == null)
            {
                characterDatabase = DatabaseLoader<CharacterDatabase>.GetOrCreateDatabase();
            }
            

            if (characterDatabase != null)
            {
                EditorGUILayout.Space();

                // 전체 레이아웃을 두 개의 영역으로 나눔
                EditorGUILayout.BeginHorizontal();

                // 1. Characters 리스트를 테이블 형식으로 표시 (1/3 비율)
                EditorGUILayout.BeginVertical(GUILayout.Width(position.width / 3));

                List<CharacterData> characters = characterDatabase.Characters;

                EditorGUILayout.LabelField("Characters", EditorStyles.boldLabel);
                tableScrollPos = EditorGUILayout.BeginScrollView(tableScrollPos);

                // 테이블 헤더
                EditorGUILayout.BeginHorizontal();
                // 테이블 헤더 및 정렬
                string[] headers = new string[] { "ID", "Name","Type" };
                var sortSelectors = new Dictionary<string, Func<CharacterData, object>>
                {
                    { "ID", character => character.CharacterID },
                    { "Name", character => character.CharacterName },
                    { "Type", character => character.CharacterType }
                };
                sortableTable.DisplaySortableTableHeader(headers, characters, sortSelectors, new float[] { 50, 150,100 }, () =>
                {
                    // 정렬 후 데이터베이스 상태 변경
                    EditorUtility.SetDirty(characterDatabase);
                });
                EditorGUILayout.EndHorizontal();

                for (int i = 0; i < characters.Count; i++)
                {
                    var character = characters[i];

                    EditorGUILayout.BeginHorizontal();

                    if (GUILayout.Button(character.CharacterID.ToString(), GUILayout.MaxWidth(50)))
                    {
                        selectedRowIndex = i;
                        selectedData = character;
                        GUI.FocusControl("");
                        EditorUtility.SetDirty(characterDatabase);
                    }

                    EditorGUILayout.LabelField(character.CharacterName, GUILayout.MaxWidth(150));
                    EditorGUILayout.LabelField(character.CharacterType.ToString(), GUILayout.MaxWidth(100));

                    GUILayout.FlexibleSpace();
                    if (GUILayout.Button("Delete", GUILayout.Width(60)))
                    {
                        characters.RemoveAt(i);
                        if (selectedRowIndex == i)
                        {
                            selectedRowIndex = -1;
                            selectedData = null;
                            GUI.FocusControl("");
                        }

                        EditorGUILayout.EndHorizontal(); // 이 부분을 추가하여 레이아웃 블록을 종료
                        break; // 삭제 후 테이블을 다시 그리기 위해 루프를 종료합니다.
                    }

                    EditorGUILayout.EndHorizontal();
                }

                EditorGUILayout.EndScrollView();

                // 요소 추가 버튼
                if (GUILayout.Button("Add New Character", GUILayout.Height(25)))
                {
                    CharacterData newCharacter = new CharacterData(); // 새로운 캐릭터 인스턴스 생성
                    characters.Add(newCharacter);

                    // 새로 추가한 캐릭터를 선택된 캐릭터로 설정
                    selectedRowIndex = characters.Count - 1;
                    selectedData = newCharacter;

                    EditorUtility.SetDirty(characterDatabase);
                }

                EditorGUILayout.EndVertical();

                // 2. 선택된 CharacterData의 필드를 편집할 수 있는 영역 (2/3 비율)
                EditorGUILayout.BeginVertical(GUILayout.Width(2 * position.width / 3));

                if (selectedData == null)
                {
                    EditorUtilityHelper.DrawSelectIdInstruction();
                }
                
                if (selectedData != null)
                {
                    EditorGUILayout.LabelField($"Edit Character : {selectedData.CharacterName}", EditorStyles.boldLabel);
                    editorScrollPos = EditorGUILayout.BeginScrollView(editorScrollPos);
                    
                    EditorUtilityHelper.SetPrivateField("_characterID", EditorGUILayout.IntField("ID", selectedData.CharacterID), selectedData);
                    EditorUtilityHelper.SetPrivateField("_characterName", EditorGUILayout.TextField("Name", selectedData.CharacterName), selectedData);
                    EditorUtilityHelper.SetPrivateField("_characterType", (ECharacterType)EditorGUILayout.EnumPopup("Type", selectedData.CharacterType), selectedData);
                    EditorUtilityHelper.SetPrivateField("_profileImage", (Sprite)EditorGUILayout.ObjectField("Profile Image", selectedData.ProfileImage, typeof(Sprite), false), selectedData);
                    

                    if (selectedData.CharacterType == ECharacterType.Enemy)
                    {
                        EditorUtilityHelper.SetPrivateField("_enemyDropGold", EditorGUILayout.IntField("Drop Gold Amount", selectedData.EnemyDropGold), selectedData);
                        EditorUtilityHelper.DisplayListField<int>(selectedData,"_dropTableIDs","Item Drop Table IDs");
                    }
                    
                    EditorGUILayout.LabelField("");
                    
                    if (selectedData.CharacterType == ECharacterType.NPC)
                    {
                        EditorUtilityHelper.DisplayListField<NPCQuest>(selectedData, "_npcQuests", "NPC Quests");    
                        EditorUtilityHelper.DisplayListField<NPCChat>(selectedData, "_npcChats", "NPC Chats");    
                    }
                     
                    if (selectedData.CharacterType != ECharacterType.NPC)
                    {
                        EditorGUILayout.LabelField("Default Attributes", EditorStyles.boldLabel);
                        var attributes = selectedData.DefaultAttributes;
                        EditorUtilityHelper.DisplayCustomType(ref attributes);
                        EditorGUILayout.LabelField("Default Abilities", EditorStyles.boldLabel);
                        var abilities = selectedData.DefaultAbilities;
                        EditorUtilityHelper.DisplayCustomType(ref abilities);     
                    }
                    


                    EditorGUILayout.EndScrollView();

                }
                
                if (selectedRowIndex!= -1 && GUILayout.Button("Save", GUILayout.Height(25)))
                {
                    EditorUtility.SetDirty(characterDatabase);
                    DatabaseLoader<CharacterDatabase>.SaveToJson();
                }
                
                EditorGUILayout.EndVertical();

                // 수평 레이아웃 끝
                EditorGUILayout.EndHorizontal();
            }
            else
            {
                EditorGUILayout.LabelField("Select a character to edit.");
            }
        }
    }
}
