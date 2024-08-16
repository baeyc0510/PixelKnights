/*
 * Class: SortableTable
 * Author: Yuchan Bae
 * Created: 2024년 8월 15일 목요일
 * Description: (Write DESCRIPTION)
 */

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Utils.Editor.Database
{
    public class SortableTable
    {
        private string _currentSortCriteria = "";
        private bool _isAscending = true;

        public void DisplaySortableTableHeader<T>(string[] headers, List<T> items, Dictionary<string, Func<T, object>> sortSelectors, float[] columnWidths, Action onSorted)
        {
            EditorGUILayout.BeginHorizontal();

            for (int i = 0; i < headers.Length; i++)
            {
                string header = headers[i];
                float width = columnWidths[i];
                string displayHeader = header;

                // 정렬 기준에 따라 화살표 추가
                if (_currentSortCriteria == header)
                {
                    displayHeader += _isAscending ? " ▼" : " ▲";
                }

                if (!sortSelectors.ContainsKey(header))
                {
                    EditorGUILayout.LabelField(header, EditorStyles.boldLabel, GUILayout.MaxWidth(width));
                }
                else if (GUILayout.Button(displayHeader, EditorStyles.boldLabel, GUILayout.MaxWidth(width))) // 버튼을 클릭하면 해당 필드로 정렬
                {
                    if (_currentSortCriteria == header)
                    {
                        _isAscending = !_isAscending; // 동일한 헤더 클릭 시 정렬 방향 변경
                    }
                    else
                    {
                        _isAscending = true; // 새로운 헤더 클릭 시 오름차순으로 초기화
                        _currentSortCriteria = header;
                    }

                    // 리스트 정렬
                    if (_isAscending)
                    {
                        items.Sort((x, y) => Comparer<object>.Default.Compare(sortSelectors[header](x), sortSelectors[header](y)));
                    }
                    else
                    {
                        items.Sort((x, y) => Comparer<object>.Default.Compare(sortSelectors[header](y), sortSelectors[header](x)));
                    }

                    // 정렬이 완료되면 onSorted 콜백 호출
                    onSorted?.Invoke();

                    // 다른 헤더들에는 화살표를 제거
                    ResetOtherHeaders(header, headers);
                }
            }

            EditorGUILayout.EndHorizontal();
        }

        private void ResetOtherHeaders(string currentHeader, string[] headers)
        {
            foreach (var header in headers)
            {
                if (header != _currentSortCriteria)
                {
                    // 다른 헤더의 상태는 자동으로 초기화됩니다.
                }
            }
        }
    }
}
