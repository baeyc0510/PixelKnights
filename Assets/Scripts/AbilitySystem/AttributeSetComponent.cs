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

                if (!Mathf.Approximately(newValue, oldValue))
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
    
    public class AttributeSetComponent : MonoBehaviour
    {
        private readonly Dictionary<EAttributeDef, Attribute> _attributes = new Dictionary<EAttributeDef, Attribute>();

        protected virtual void Awake()
        {
            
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
        public void UpdateAttributeValue()
        {
            foreach (var attribute in _attributes.Values)
            {
                attribute.Value = attribute.CurrentValue;
            }
        }
    }
}