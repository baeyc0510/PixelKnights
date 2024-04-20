/*
 * Class: AbilityInputConfig
 * Author: Yuchan Bae
 * Created: 2024년 4월 1일 월요일
 * Description: 입력에 대응되는 어빌리티 태그를 매핑
 */

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Inputs
{
    [System.Serializable]
    public struct AbilityInputInfo
    {
        public EInputAction InputAction;
        public EGameplayTag AbilityTag;
    }
    [CreateAssetMenu(fileName = "AbilityInputConfig", menuName = "Inputs/Ability", order = 0)]
    public class AbilityInputConfig : ScriptableObject
    {
        public List<AbilityInputInfo> AbilityInputInfos;
    }
}