/*
 * Class: Effect
 * Author: Yuchan Bae
 * Created: 오후 6:37:41
 * Description: (Write DESCRIPTION)
 */

using System.Collections.Generic;
using UnityEngine;

namespace AbilitySystem.Effect
{
    
    [CreateAssetMenu(fileName = "Effect", menuName = "AbilitySystem/Effect", order = 0)]
    public class EffectData : ScriptableObject
    {
        public EEffectDurationPolicy DurationPolicy;
        public float Duration;
        public float Period;
        public List<EffectModifier> Modifiers = new List<EffectModifier>();

        public bool IsPeriodic
        {
            get
            {
                return (DurationPolicy != EEffectDurationPolicy.Instant && Period > 0.000001f);
            }
        }
    }
}