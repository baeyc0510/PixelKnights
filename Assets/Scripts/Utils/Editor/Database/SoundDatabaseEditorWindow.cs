/*
 * Class: SoundDatabaseEditorWindow
 * Author: Yuchan Bae
 * Created: 2024년 8월 16일 금요일
 * Description: (Write DESCRIPTION)
 */

using Database;
using Sound;
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Utils.Editor.Database
{
    public class SoundDatabaseEditorWindow : EditorWindow
    {
        private SoundDatabase soundDatabase;
        private Vector2 tableScrollPos;
        private Vector2 editorScrollPos;
        private int selectedRowIndex = -1;
        private SFXInfo selectedData;
        private SortableTable sortableTable = new SortableTable();
        
        [MenuItem("Window/Database Editor/Sound Database Editor")]
        public static void ShowWindow()
        {
            GetWindow<SoundDatabaseEditorWindow>("Sound Database Editor");
        }

        void OnGUI()
        {
            if (soundDatabase == null)
            {
                soundDatabase = DatabaseLoader<SoundDatabase>.GetOrCreateDatabase();
                soundDatabase?.InitDatabase();
            }
            
            if (soundDatabase != null)
            {
                EditorGUILayout.Space();

                // 전체 레이아웃을 두 개의 영역으로 나눔
                EditorGUILayout.BeginHorizontal();

                EditorGUILayout.BeginVertical(GUILayout.Width(position.width / 2));
                
                List<SFXInfo> sounds = soundDatabase.Sounds;

                EditorGUILayout.LabelField("Sounds", EditorStyles.boldLabel);
                tableScrollPos = EditorGUILayout.BeginScrollView(tableScrollPos);

                // 테이블 헤더
                EditorGUILayout.BeginHorizontal();
                
                // 테이블 헤더 및 정렬
                string[] headers = new string[] { "SoundName", "SoundType", "Clips" };
                var sortSelectors = new Dictionary<string, Func<SFXInfo, object>>
                {
                    { "SoundName", sound => sound.SoundName },
                    { "SoundType", sound => sound.SoundType }
                };
                
                sortableTable.DisplaySortableTableHeader(headers, sounds, sortSelectors, new float[] { 150, 100,50 }, () =>
                {
                    // 정렬 후 데이터베이스 상태 변경
                    EditorUtility.SetDirty(soundDatabase);
                });
                
                EditorGUILayout.EndHorizontal();

                for (int i = 0; i < sounds.Count; i++)
                {
                    SFXInfo soundData = sounds[i];

                    EditorGUILayout.BeginHorizontal();

                    if (GUILayout.Button(soundData.SoundName.ToString(), GUILayout.MaxWidth(150)))
                    {
                        selectedRowIndex = i;
                        selectedData = soundData;
                        GUI.FocusControl("");
                        EditorUtility.SetDirty(soundDatabase);
                    }

                    EditorGUILayout.LabelField(soundData.SoundType.ToString(), GUILayout.MaxWidth(100));
                    EditorGUILayout.LabelField(soundData.Clips.Count.ToString(), GUILayout.MaxWidth(50));

                    GUILayout.FlexibleSpace();

                    if (GUILayout.Button("Reset", GUILayout.Width(60)))
                    {
                        sounds[i].Reset();
                        GUI.FocusControl("");
                        EditorGUILayout.EndHorizontal();
                        EditorUtility.SetDirty(soundDatabase);
                        break;
                    }

                    EditorGUILayout.EndHorizontal();
                }

                EditorGUILayout.EndScrollView();
                EditorGUILayout.EndVertical();

                EditorGUILayout.BeginVertical(GUILayout.Width(position.width / 2));

                if (selectedData == null)
                {
                    EditorUtilityHelper.DrawSelectIdInstruction();
                }
                
                if (selectedData != null)
                {
                    editorScrollPos = EditorGUILayout.BeginScrollView(editorScrollPos);

                    // 선택된 SFXInfo의 필드를 편집할 수 있는 영역
                    EditorGUILayout.LabelField($"Edit {selectedData.SoundName.ToString()}", EditorStyles.boldLabel);
                    selectedData.SoundType = (ESoundType)EditorGUILayout.EnumPopup("Sound Type", selectedData.SoundType);
                    selectedData.PlayType = (ESoundPlayType)EditorGUILayout.EnumPopup("Play Type", selectedData.PlayType);
                    selectedData.SelectRandom = EditorGUILayout.Toggle("Play Random Audio Clip", selectedData.SelectRandom);
                    EditorUtilityHelper.DisplayListField<AudioClip>(selectedData, "Clips", "Audio Clips to Play");
                    EditorGUILayout.EndScrollView();
                }

                if (selectedRowIndex!= -1 && GUILayout.Button("Save", GUILayout.Height(25)))
                {
                    EditorUtility.SetDirty(soundDatabase);
                    DatabaseLoader<SoundDatabase>.SaveToJson();
                }
                
                EditorGUILayout.EndVertical();
                // 수평 레이아웃 끝
                EditorGUILayout.EndHorizontal();
            }
            else
            {
                EditorGUILayout.LabelField("Select a Sound Database to edit.");
            }
        }
    }
}