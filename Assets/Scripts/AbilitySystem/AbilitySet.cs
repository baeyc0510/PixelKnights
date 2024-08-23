/*
 * Class: AbilitySet
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: 캐릭터에 부여할 어빌리티 목록
 */

using System.Collections.Generic;
using System.Linq;

namespace AbilitySystem
{
    [System.Serializable]
    public class AbilitySet
    {
        public List<AbilitySpec> Abilities = new List<AbilitySpec>();

        /// <summary>
        /// 목록의 어빌리티 중 이름에 해당하는 첫번 째 Spec을 반환
        /// </summary>
        public AbilitySpec GetSpecByName(string abilityName)
        {
            AbilitySpec ret = Abilities.First((spec => spec.AbilityName == abilityName));
            return ret;
        }
    }
}