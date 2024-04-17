/*
 * Class: AbilityTypes
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: (Write DESCRIPTION)
 */

using System;
using System.Collections.Generic;
using AbilitySystem.Ability;
using UnityEngine;
using Utils.GameplayTags;

namespace AbilitySystem
{
    public enum EAbilityInstancingPolicy
    {
        InstancePerCharacter,
        InstancePerActivation
    }

    public enum EAbilityActivationType
    {
        Active,
        Passive
    }
    
    [Serializable]
    public struct AbilitySpec
    {
        
        [SerializeField]
        private string _abilityName;
        public string AbilityName
        {
            get
            {
                return _abilityName;
            }
        }
        
        public int AbilityLevel;
        
        
        public AbilitySpec(string abilityName, int level = 0)
        {
            _abilityName = abilityName;
            AbilityLevel = level;
        }
        
        public override int GetHashCode()
        {
            return HashCode.Combine(AbilityName);
        }
        public override bool Equals(object obj)
        {
            if (obj is AbilitySpec other)
            {
                return (this.AbilityName == other.AbilityName) && (this.AbilityLevel == other.AbilityLevel);
            }

            return false;
        }
    }

    public class AbilityActivationInfo
    {
        public AbilitySystemComponent Owner { get; private set; }
        public AbilitySpec Spec
        {
            get;
            private set;
        }
        public AbilityBase Ability
        {
            get;
            private set;
        }
        
        public GameplayTagContainer AbilityTags
        {
            get;
            private set;
        }
        
        public GameplayTagContainer AbilityBlockTags
        {
            get;
            private set;
        }
        public GameplayTagContainer AbilityCancelTags
        {
            get;
            private set;
        }

        public long ActivationCount { get; private set; } = 0;
        private float _lastActivateTime = 0.0f;
        private float _coolDownFactor = 0.0f;

        /// <summary>
        /// 어빌리티의 쿨타임 설정값
        /// </summary>
        public float CoolDownDuration
        {
            get
            {
                return Ability.CoolDownDuration;
            }
        }
        
        /// <summary>
        /// 어빌리티의 남은 쿨타임
        /// </summary>
        public float CoolTimeRemaining
        {
            get
            {
                if (ActivationCount > 0)
                {
                    float remain = Mathf.Max(0.0f, Ability.CoolDownDuration + _coolDownFactor - (Time.time - _lastActivateTime));    
                    return remain;
                }

                return 0.0f;
            }
            set
            {
                _coolDownFactor = Mathf.Max(-Ability.CoolDownDuration, value);
            }
        }

        /// <summary>
        /// 어빌리티의 마지막 활성 시간을 갱신
        /// </summary>
        public void UpdateActivateTime()
        {
            _lastActivateTime = Time.time;
            ActivationCount++;
        }
        
        public bool Init(AbilitySystemComponent owner, AbilitySpec spec)
        {
            Owner = owner;
            Spec = spec;
            
            GameObject go = GameplayLibrary.InstantiatePrefab($"Ability_{Spec.AbilityName}", Owner.AbilityRoot.transform);
            
            if (go == null)
            {
                return false;
            }
            
            AbilityBase instance = go.GetComponent<AbilityBase>();

            if (instance == null)
            {
                GameplayLibrary.Destroy(go);
                return false;
            }
            
            Ability = instance;
            AbilityTags = Ability.AbilityTags;
            AbilityBlockTags = Ability.BlockAbilityTags;
            AbilityCancelTags = Ability.CancelAbilityTags;

            return true;
        }
    }
}