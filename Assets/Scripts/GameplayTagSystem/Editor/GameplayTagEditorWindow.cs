/*
 * Class: GameplayTagEditor
 * Author: Yuchan Bae
 * Created: 2024년 8월 25일 일요일
 * Description: (Write DESCRIPTION)
 */

using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace GameplayTagSystem.Editor
{
    public class GameplayTagEditorWindow : EditorWindow
    { 
        private List<string> _tags = new List<string>();  // 순서가 있는 태그 목록
        private string _newTag = "";  // 새로운 태그 입력 필드
        private Vector2 _scrollPosition;  // 스크롤 위치 저장 변수

        [MenuItem("Window/GameplayTag Editor")]
        public static void ShowWindow()
        {
            GetWindow<GameplayTagEditorWindow>("GameplayTag Editor");
        }

        private void OnEnable()
        {
            // GameplayTagManager 초기화
            GameplayTagManager.Initialize();
            LoadTagValues();
        }

        private void LoadTagValues()
        {
            _tags = GameplayTagManager.GetLiteralTags().ToList();
        }

        private void OnGUI()
        {
            // 태그 추가 필드를 먼저 표시
            DrawNewTagField();

            GUILayout.Space(10);

            // 스크롤 가능한 영역으로 태그 목록 표시
            _scrollPosition = GUILayout.BeginScrollView(_scrollPosition);
            DrawTagList();
            GUILayout.EndScrollView();

            GUILayout.Space(10);

            if (GUILayout.Button("Save Tags"))
            {
                SaveTags();
            }
        }

        private void DrawNewTagField()
        {
            GUILayout.Label("Add a new Tag", EditorStyles.boldLabel);
            
            GUILayout.BeginHorizontal();
            _newTag = GUILayout.TextField(_newTag);

            if (GUILayout.Button("Add Tag",GUILayout.MaxWidth(60)) && !string.IsNullOrEmpty(_newTag))
            {
                AddTag(_newTag);
                _newTag = "";  // 입력 필드를 초기화
            }
            GUILayout.EndHorizontal();
        }

        private void AddTag(string newTag)
        {
            if (_tags.Contains(newTag))
            {
                return;
            }
            
            // 부모 태그들과 함께 새로운 태그를 tags에 추가
            var parentTags = GameplayTagManager.GetParentLiteralTags(newTag);
            foreach (var parentTag in parentTags)
            {
                if (!_tags.Contains(parentTag))
                {
                    _tags.Add(parentTag);
                }
            }
            _tags.Add(newTag);
            _tags.Sort();
            Repaint();  // 태그 목록을 다시 그리도록 강제
        }

        // Tag 목록 표시
        private void DrawTagList()
        {
            GUILayout.Label("GameplayTags", EditorStyles.boldLabel);
            for (int i = 0; i < _tags.Count; i++)
            {
                GUILayout.BeginHorizontal();
                
                // 계층 수준에 따라 들여쓰기 추가
                int level = _tags[i].Count(c => c == '.');
                GUILayout.Space(10 * level);
                
                // 태그 텍스트 필드
                _tags[i] = GUILayout.TextField(_tags[i], GUILayout.ExpandWidth(true));
                
                GUIStyle centeredButtonStyle = new GUIStyle(GUI.skin.button);
                centeredButtonStyle.alignment = TextAnchor.MiddleCenter; // 텍스트 가운데 정렬
                
                Color originalColor = GUI.backgroundColor;
                // 추가 버튼
                GUI.backgroundColor = new Color(0.1f, 1.0f, 0.1f, 1.0f);
                if (GUILayout.Button("+",centeredButtonStyle, GUILayout.Width(20)))
                {
                    AddTag(_tags[i]+".NEWTAG");
                    i++;
                }
                
                // 삭제 버튼
                GUI.backgroundColor = new Color(1.0f, 0.1f, 0.1f, 1.0f);
                if (GUILayout.Button("✕",centeredButtonStyle, GUILayout.Width(20)))
                {
                    _tags.RemoveAt(i);
                    i--;
                }
                
                GUI.backgroundColor = originalColor;
                GUILayout.EndHorizontal();
            }
        }

        private void SaveTags()
        {
            // 태그 목록을 GameplayTagManager에 업데이트하고 저장
            GameplayTagManager.UpdateLiteralTags(new HashSet<string>(_tags));
            LoadTagValues();  // 업데이트된 태그 목록 다시 로드
            Repaint();  // 태그 목록을 다시 그리도록 강제
        }
    }
}