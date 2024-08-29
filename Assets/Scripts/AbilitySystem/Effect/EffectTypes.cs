/*
 * Class: EffectTypes
 * Author: Yuchan Bae
 * Created: 2024년 4월 18일 목요일
 * Description: Effect의 Data Types
 */

using System;
using System.Collections.Generic;
using UnityEngine;

namespace AbilitySystem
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
    
    public enum EEffectDurationPolicy
    {
        Instant,
        HasDuration,
        Infinite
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
        public float FloatMagnitude;    // if EffectcalcType == SetFloatMagnitude
        public AttributeBasedMagnitudeInfo AttributeBasedMagnitude;    // if EffectcalcType == AttributeBased
        
        /// <summary>
        /// Modifier의 적용 값을 반환
        /// </summary>
        public float GetMagnitude(AttributeSetComponent attributeSetComponent)
        {
            if (EffectCalcType == EEffectCalcType.SetFloatMagnitude)
            {
                return FloatMagnitude;
            }
            else if (EffectCalcType == EEffectCalcType.AttributeBased && attributeSetComponent != null)
            {
                AttributeBasedMagnitudeInfo info = AttributeBasedMagnitude;
                Attribute attribute = attributeSetComponent.GetAttribute(info.BaseAttribute);
                return (info.Coefficient * (attribute.Value + info.PreMultiplyAdditive) + info.PostMultiplyAdditive);
            }

            return 0.0f;
        }
    }

    // Applied Effect의 실행 정보
    public class EffectExecutionInfo
    {
        private EffectData _effectData;
        private bool _executed = false;
        private Dictionary<EModifierOp, List<EffectModifier>> _modifierOpListMap =
            new Dictionary<EModifierOp, List<EffectModifier>>();
        public EffectData Data => _effectData;
        public float FirstExecutionTime;
        public float LastExecutionTime;
        public delegate void OnEffectExecuteSignature(EffectData effectData);
        public OnEffectExecuteSignature OnEffectExecute;
        
        public EffectExecutionInfo(EffectData data)
        {
            FirstExecutionTime = 0.0f;
            _effectData = data;

            foreach (EModifierOp modifierOp in Enum.GetValues(typeof(EModifierOp)))
            {
                _modifierOpListMap[modifierOp] =new List<EffectModifier>();
            }
            
            foreach (var modifier in _effectData.Modifiers)
            {
                _modifierOpListMap[modifier.ModifierOp].Add(modifier);
            }
        }
        
        public EEffectDurationPolicy DurationPolicy => _effectData.DurationPolicy;
        public bool IsPeriodic => _effectData.IsPeriodic;

        public float Duration => _effectData.Duration;

        public float Period => _effectData.Period;

        public bool ExecutePeriodicOnApplication => _effectData.ExecutePeriodicOnApplication;
        
        public List<EffectModifier> AddModifiers
        {
            get
            {
                return _modifierOpListMap.GetValueOrDefault(EModifierOp.Add, new List<EffectModifier>());
            }
        }
        public List<EffectModifier> MultiplyModifiers
        {
            get
            {
                return _modifierOpListMap.GetValueOrDefault(EModifierOp.Multiply, new List<EffectModifier>());
            }
        }
        public List<EffectModifier> OverrideModifiers
        {
            get
            {
                return _modifierOpListMap.GetValueOrDefault(EModifierOp.Override, new List<EffectModifier>());
            }
        }
        
        public void UpdateExecutionTime()
        {
            if (!_executed)
            {
                FirstExecutionTime = Time.time;
                _executed = true;
            }

            LastExecutionTime = Time.time;
        }

        public void OnExecute()
        {
            UpdateExecutionTime();
            OnEffectExecute?.Invoke(_effectData);
        }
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