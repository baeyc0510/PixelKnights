/*
 * Class: AbilitySet
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: 캐릭터에 부여할 어빌리티 목록
 */

using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AbilitySystem
{
    [CreateAssetMenu(fileName = "AbilitySet", menuName = "AbilitySystem/AbilitySet", order = 0)]
    public class AbilitySet : ScriptableObject
    {
        public List<AbilitySpec> Abilities = new List<AbilitySpec>();

        /// <summary>
        /// 목록의 어빌리티 중 이름에 해당하는 첫번 째 Spec을 반환
        /// </summary>
        /// <param name="abilityName">찾을 어빌리티 이름</param>
        /// <returns>찾은 어빌리티 Spec</returns>
        public AbilitySpec GetSpecByName(string abilityName)
        {
            AbilitySpec ret = Abilities.First((spec => spec.AbilityName == abilityName));
            return ret;
        }
    }
}