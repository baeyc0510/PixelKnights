/*
 * Class: UI_InputConfig
 * Author: Yuchan Bae
 * Created: 2024년 4월 1일 월요일
 * Description: UI입력에 대응되는 UI 프리팹을 매핑
 */

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Inputs
{
    [System.Serializable]
    public struct UIInputInfo
    {
        public EInputAction InputAction;
        public GameObject UIPrefab;
    }
    [CreateAssetMenu(fileName = "UIInputConfig", menuName = "Inputs/InputConfig", order = 0)]
    public class UIInputConfig : ScriptableObject
    {
        public List<UIInputInfo> UIInputInfos;
    }
}