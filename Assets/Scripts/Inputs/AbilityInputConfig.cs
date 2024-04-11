/*
 * Class: UI_InputConfig
 * Author: Yuchan Bae
 * Created: 2024년 4월 1일 월요일
 * Description: UI입력에 대응되는 UI 프리펩을 매핑
 */

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Inputs
{
    [System.Serializable]
    public struct AbilityInputInfo
    {
        public string ActionName;
        public EGameplayTag AbilityTag;
    }
    [CreateAssetMenu(fileName = "AbilityInputConfig", menuName = "Inputs/Ability", order = 0)]
    public class AbilityInputConfig : ScriptableObject
    {
        public List<AbilityInputInfo> AbilityInputInfos;
    }
}