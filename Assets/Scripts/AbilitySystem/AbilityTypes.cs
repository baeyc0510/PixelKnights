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

    public enum EAbilityGrantPolicy
    {
        GiveAbility,
        GiveAndActivateOnce
    }

    [Serializable]
    public struct AbilityGrantInfo
    {
        public EAbilityGrantPolicy AbilityGrantPolicy;
        public AbilitySpec AbilityToGrant;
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

        public bool IsValid()
        {
            return (!string.IsNullOrEmpty(_abilityName));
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
    public enum EAbilityNotifyType
    {
        OnActivate,
        OnEnd,
        OnCanceled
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
        public float CoolDownFactor = 0.0f;

        /// <summary>
        /// 어빌리티의 쿨타임 설정값
        /// </summary>
        public float CoolDownDuration
        {
            get
            {
                if (Ability != null)
                {
                    return Ability.CoolDownDuration;    
                }

                return 0.0f;
            }
        }
        
        /// <summary>
        /// 어빌리티의 남은 쿨타임
        /// </summary>
        public float CoolTimeRemaining
        {
            get
            {
                if (ActivationCount > 0 && Ability != null)
                {
                    float remain = Mathf.Max(0.0f, Ability.CoolDownDuration + CoolDownFactor - (Time.time - _lastActivateTime));    
                    return remain;
                }

                return 0.0f;
            }
            set
            {
                if (Ability != null)
                {
                    _lastActivateTime = Mathf.Max(_lastActivateTime + CoolTimeRemaining - value, Time.time);
                }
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