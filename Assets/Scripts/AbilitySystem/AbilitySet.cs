/*
 * Class: AbilitySet
 * Author: Yuchan Bae
 * Created: 오후 12:06:28
 * Description: (Write DESCRIPTION)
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

        public AbilitySpec GetSpecByName(string abilityName)
        {
            AbilitySpec ret = Abilities.First((spec => spec.AbilityName == abilityName));
            return ret;
        }
    }
}