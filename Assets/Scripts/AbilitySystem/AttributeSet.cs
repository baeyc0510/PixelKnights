/*
 * Class: AttributeSet
 * Author: Yuchan Bae
 * Created: 2024년 4월 17일 수요일
 * Description: AbilitySystem Attributes
 */

using System.Collections.Generic;
using UnityEngine;

namespace AbilitySystem
{
    public enum EAttributeDef
    {
        None,
        Health,
        MaxHealth,
        AttackPower,
        Armor,
        DamageReduction
    }

    public class Attribute
    {
        public EAttributeDef AttributeDef;
        private float _baseValue = 0.0f;

        public float BaseValue
        {
            get => _baseValue;
            set => _baseValue = value;
        }
        public float CurrentValue = 0.0f;
        private float _value = 0.0f;
        public float Value
        {
            get => _value;
            set
            {
                float oldValue = _value;
                float newValue = value;
                if (PreAttributeChanged != null)
                {
                    newValue = PreAttributeChanged.Invoke(value);
                }
                _value = newValue;

                if (Mathf.Abs(newValue - oldValue) > 0.000001f)
                {
                    OnAttributeValueChanged?.Invoke(oldValue,newValue);
                }
            }
        }

        public delegate float PreAttributeChangedSignature(float newValue);

        public PreAttributeChangedSignature PreAttributeChanged;
        public delegate void AttributeChangedSignature(float oldValue, float currentValue);
        public AttributeChangedSignature OnAttributeValueChanged;

        public Attribute(EAttributeDef attributeDef)
        {
            AttributeDef = attributeDef;
            BaseValue = 0.0f;
            CurrentValue = 0.0f;
        }
    }
    
    public class AttributeSet : InitBase
    {
        private readonly Dictionary<EAttributeDef, Attribute> _attributes = new Dictionary<EAttributeDef, Attribute>();

        protected override bool Initialize()
        {
            base.Initialize();
            GetAttribute(EAttributeDef.Health).PreAttributeChanged = value =>
            {
                if (MaxHealth > 0.000001f)
                {
                    return Mathf.Clamp(value, 0.0f, MaxHealth);    
                }
                else if (value > 0.0f)
                {
                    return value;
                }

                return 0.0f;
            };
            GetAttribute(EAttributeDef.MaxHealth).PreAttributeChanged = value =>
            {
                var health = GetAttribute(EAttributeDef.Health);
                health.BaseValue = Mathf.Clamp(health.BaseValue, 0.0f, value);
                health.CurrentValue = Mathf.Clamp(health.CurrentValue, 0.0f, value);
                health.Value = Mathf.Clamp(health.Value, 0.0f, value);
                return value;
            };
            GetAttribute(EAttributeDef.Armor).PreAttributeChanged = (value) => Mathf.Clamp(value, 0.0f, 100.0f);
            GetAttribute(EAttributeDef.DamageReduction).PreAttributeChanged = (value) => Mathf.Clamp(value, 0.0f, 100.0f);
            return true;
        }
        public float Health
        {
            get => GetAttribute(EAttributeDef.Health).Value;
            set
            {
                Attribute attribute = GetAttribute(EAttributeDef.Health);
                attribute.BaseValue = value;
                attribute.Value = value;
            }
        }
        public float MaxHealth
        {
            get => GetAttribute(EAttributeDef.MaxHealth).Value;
            set
            {
                Attribute attribute = GetAttribute(EAttributeDef.MaxHealth);
                attribute.BaseValue = value;
                attribute.Value = value;
            }
        }
        public float AttackPower
        {
            get => GetAttribute(EAttributeDef.AttackPower).Value;
            set
            {
                Attribute attribute = GetAttribute(EAttributeDef.AttackPower);
                attribute.BaseValue = value;
                attribute.Value = value;
            }
        }

        public float Armor
        {
            get => GetAttribute(EAttributeDef.Armor).Value;
            set
            {
                Attribute attribute = GetAttribute(EAttributeDef.Armor);
                attribute.BaseValue = value;
                attribute.Value = value;
            }
        }

        public float DamageReduction
        {
            get => GetAttribute(EAttributeDef.DamageReduction).Value;
            set
            {
                Attribute attribute = GetAttribute(EAttributeDef.DamageReduction);
                attribute.BaseValue = value;
                attribute.Value = value;
            }
        }

        public Attribute GetAttribute(EAttributeDef attributeDef)
        {
            if (!_attributes.ContainsKey(attributeDef))
            {
                _attributes.Add(attributeDef,new Attribute(attributeDef));
            }

            return _attributes[attributeDef];
        }

        public void InitAttributeCurrentValue()
        {
            foreach (var attribute in _attributes.Values)
            {
                attribute.CurrentValue = attribute.BaseValue;
            }
        }
        public void UpdateAttributeCurrentValue()
        {
            foreach (var attribute in _attributes.Values)
            {
                attribute.Value = attribute.CurrentValue;
            }
        }
    }
}