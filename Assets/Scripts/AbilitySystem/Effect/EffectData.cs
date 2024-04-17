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
    public enum EModifierOp
    {
        Add,
        Multiply
    }
    public class EffectModifier
    {
        public EAttributeDef AttributeDef;
        public EModifierOp ModifierOp;
        public float Magnitude;
    }

    public enum EEffectDurationPolicy
    {
        Instant,
        HasDuration,
        Infinite
    }
    
    [CreateAssetMenu(fileName = "FILENAME", menuName = "MENUNAME", order = 0)]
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
                return Period > 0.000001f;
            }
        }
    }
}