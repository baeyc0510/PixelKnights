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

    public enum EEffectCalcType
    {
        SetFloatMagnitude,
        AttributeBased
    }
    [System.Serializable]
    public struct AttributeBasedMagnitudeInfo
    {
        public EAttributeDef BaseAttribute;
        public float Coefficient;
        public float PreMultiplyAdditive;
        public float PostMultiplyAdditive;
    }
    [System.Serializable]
    public class EffectModifier
    {
        public EAttributeDef AttributeDef;
        public EModifierOp ModifierOp;
        public EEffectCalcType EffectCalcType;
        public float FloatMagnitude;
        public AttributeBasedMagnitudeInfo AttributeBasedMagnitude;

        private float _baseValue = 0.0f;
        public float GetMagnitude(AttributeSet attributeSet)
        {
            if (EffectCalcType == EEffectCalcType.SetFloatMagnitude)
            {
                return FloatMagnitude;
            }
            else if (EffectCalcType == EEffectCalcType.AttributeBased)
            {
                AttributeBasedMagnitudeInfo info = AttributeBasedMagnitude;
                Attribute attribute = attributeSet.GetAttribute(info.BaseAttribute);
                if (Mathf.Approximately(_baseValue, 0.0f))
                {
                    _baseValue = attribute.Value;
                }
                return (info.Coefficient * (_baseValue + info.PreMultiplyAdditive) + info.PostMultiplyAdditive);
            }

            return 0.0f;
        }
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