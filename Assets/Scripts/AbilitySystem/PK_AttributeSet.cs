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
    public class PK_AttributeSet : AttributeSetComponent
    {
        protected override void Awake()
        {
            base.Awake();
            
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
    }
}