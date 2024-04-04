/*
 * Class: UI_InputConfig
 * Author: Yuchan Bae
 * Created: 2024년 4월 1일 월요일
 * Description: UI입력에 대응되는 UI 프리펩을 매핑
 */

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UI
{
    [System.Serializable]
    public struct UIInputInfo
    {
        public string ActionName;
        public GameObject UIPrefab;
    }
    [CreateAssetMenu(fileName = "UIInputConfig", menuName = "UI/InputConfig", order = 0)]
    public class UI_InputConfig : ScriptableObject
    {
        public List<UIInputInfo> InputUIMap;
    }
}