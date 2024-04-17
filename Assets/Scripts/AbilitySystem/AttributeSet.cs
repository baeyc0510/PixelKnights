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
        AttackPower,
        Armor
    }

    public class Attribute
    {
        public EAttributeDef AttributeDef;
        public float BaseValue;
        public float CurrentValue;
        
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
        public Attribute HealthAttribute = new Attribute(EAttributeDef.Health);
        public Attribute AttackPowerAttribute = new Attribute(EAttributeDef.AttackPower);
        public Attribute ArmorAttribute = new Attribute(EAttributeDef.Armor);

        public float Health
        {
            get
            {
                return HealthAttribute.CurrentValue;
            }
        }

        public float AttackPower
        {
            get
            {
                return AttackPowerAttribute.CurrentValue;
            }
        }

        public float Armor
        {
            get
            {
                return ArmorAttribute.CurrentValue;
            }
        }

        public Attribute GetAttribute(EAttributeDef attributeDef)
        {
            if (_attributes.TryGetValue(attributeDef, out var attribute))
            {
                return attribute;
            }

            return null;
        }
    }
}