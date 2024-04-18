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
        Multiply,
        Override
    }
    [System.Serializable]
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

    public class EffectExecutionInfo
    {
        private EffectData _effectData;
        public List<EffectModifier> AddModifiers = new List<EffectModifier>();
        public List<EffectModifier> MultiplyModifiers = new List<EffectModifier>();
        public List<EffectModifier> OverrideModifiers = new List<EffectModifier>();
        public long ExecutionCount = 0;
        public float FirstExecutionTime = 0.0f;
        public float LastExecutionTime = 0.0f;

        public void UpdateExecutionTime()
        {
            if (ExecutionCount == 0)
            {
                FirstExecutionTime = Time.time;
            }

            LastExecutionTime = Time.time;
            ExecutionCount++;
        }
        public EffectExecutionInfo(EffectData data)
        {
            _effectData = data;
            
            foreach (var modifier in _effectData.Modifiers)
            {
                if (modifier.ModifierOp == EModifierOp.Add)
                {
                    AddModifiers.Add(modifier);
                }
                else if(modifier.ModifierOp == EModifierOp.Multiply)
                {
                    MultiplyModifiers.Add(modifier);
                }
                else if (modifier.ModifierOp == EModifierOp.Override)
                {
                    OverrideModifiers.Add(modifier);
                }
            }
        }
        
        
        public EEffectDurationPolicy DurationPolicy
        {
            get
            {
                return _effectData.DurationPolicy;
            }
        }
        public bool IsPeriodic
        {
            get
            {
                return _effectData.IsPeriodic;
            }
        }

        public float Duration
        {
            get
            {
                return _effectData.Duration;
            }
        }

        public float Period
        {
            get
            {
                return _effectData.Period;
            }
        }

        public SceneObject SourceObject = null;
    }

    public struct EffectHandle
    {
        private int _id;
        public EffectHandle(int id = -1)
        {
            _id = id;
        }
    }
    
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