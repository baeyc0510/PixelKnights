/*
 * Class: EffectTypes
 * Author: Yuchan Bae
 * Created: 2024년 4월 18일 목요일
 * Description: Effect의 Data Types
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
        // Calculated Magnitude = Coefficient * (Base Attribute value + PreMultiplyAdditive ) + PostMultiplyAdditive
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
        // if EffectcalcType == SetFloatMagnitude
        public float FloatMagnitude;
        // if EffectcalcType == AttributeBased
        public AttributeBasedMagnitudeInfo AttributeBasedMagnitude;
        
        /// <summary>
        /// Modifier의 적용 값
        /// </summary>
        /// <param name="attributeSet">Target Attribute Set</param>
        /// <returns>Calculated Magnitude</returns>
        public float GetMagnitude(AttributeSet attributeSet)
        {
            if (EffectCalcType == EEffectCalcType.SetFloatMagnitude)
            {
                return FloatMagnitude;
            }
            else if (EffectCalcType == EEffectCalcType.AttributeBased && attributeSet != null)
            {
                AttributeBasedMagnitudeInfo info = AttributeBasedMagnitude;
                Attribute attribute = attributeSet.GetAttribute(info.BaseAttribute);
                return (info.Coefficient * (attribute.Value + info.PreMultiplyAdditive) + info.PostMultiplyAdditive);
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

    // Applied Effect의 실행 정보
    public class EffectExecutionInfo
    {
        private EffectData _effectData;
        public List<EffectModifier> AddModifiers = new List<EffectModifier>();
        public List<EffectModifier> MultiplyModifiers = new List<EffectModifier>();
        public List<EffectModifier> OverrideModifiers = new List<EffectModifier>();
        public long ExecutionCount;
        public float FirstExecutionTime;
        public float LastExecutionTime;

        public delegate void OnEffectExecuteSignature(EffectModifier modifier);
        public OnEffectExecuteSignature OnEffectExecute = null;
        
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
            FirstExecutionTime = 0.0f;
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

        public bool ExecutePeriodicOnApplication
        {
            get
            {
                return _effectData.ExecutePeriodicOnApplication;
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

        public bool IsValid()
        {
            return _id > -1;
        }
    }
}