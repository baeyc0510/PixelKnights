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
    [CreateAssetMenu(fileName = "UIInputConfig", menuName = "UI", order = 0)]
    public class UI_InputConfig : ScriptableObject
    {
        public List<UIInputInfo> InputUIMap;
    }
}