/*
 * Class: AttributeSet
 * Author: Yuchan Bae
 * Created: 2024년 4월 17일 수요일
 * Description: (Write DESCRIPTION)
 */

using System.Collections.Generic;

namespace AbilitySystem
{
    public enum EAttributeDef
    {
        None,
        Health,
        MaxHealth,
        AttackPower,
        Armor
    }

    public class Attribute
    {
        public EAttributeDef AttributeDef;
        public float BaseValue;
        private float _currentValue = 0.0f;
        public float CurrentValue
        {
            get { return _currentValue; }
            set
            {
                float oldValue = _currentValue;
                float newValue = PreAttributeChanged?.Invoke(value) ?? value;
                _currentValue = newValue;
                OnAttributeValueChanged?.Invoke(oldValue,newValue);
            }
        }

        public float Value
        {
            get { return CurrentValue; }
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
    
    public class AttributeSet
    {
        private Dictionary<EAttributeDef, Attribute> _attributes = new Dictionary<EAttributeDef, Attribute>();
        public float Health
        {
            get
            {
                return GetAttribute(EAttributeDef.Health).CurrentValue;
            }
            set
            {
                Attribute attribute = GetAttribute(EAttributeDef.Health);
                attribute.BaseValue = value;
                attribute.CurrentValue = value;
            }
        }
        public float MaxHealth
        {
            get
            {
                return GetAttribute(EAttributeDef.MaxHealth).CurrentValue;
            }
            set
            {
                Attribute attribute = GetAttribute(EAttributeDef.MaxHealth);
                attribute.BaseValue = value;
                attribute.CurrentValue = value;
            }
        }
        public float AttackPower
        {
            get
            {
                return GetAttribute(EAttributeDef.AttackPower).CurrentValue;
            }
            set
            {
                Attribute attribute = GetAttribute(EAttributeDef.AttackPower);
                attribute.BaseValue = value;
                attribute.CurrentValue = value;
            }
        }

        public float Armor
        {
            get
            {
                return GetAttribute(EAttributeDef.Armor).CurrentValue;
            }
            set
            {
                Attribute attribute = GetAttribute(EAttributeDef.Armor);
                attribute.BaseValue = value;
                attribute.CurrentValue = value;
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
    }
}