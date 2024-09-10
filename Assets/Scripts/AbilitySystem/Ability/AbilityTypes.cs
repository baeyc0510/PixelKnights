/*
 * Class: AbilityTypes
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: Ability Data Types
 */

using System;
using GameplayTagSystem;
using GameplayTagSystem.Event;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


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

    public enum EAbilityEventType
    {
        OnActivate,
        OnEnd,
        OnCancel,
    }

    [Serializable]
    public struct AbilityGrantInfo
    {
        public EAbilityGrantPolicy AbilityGrantPolicy;
        public AbilitySpec AbilityToGrant;
    }
    
    [Serializable]
    public class AbilitySpec
    {
        [SerializeField] private GameObject _abilityPrefab;
        public GameObject AbilityPrefab => _abilityPrefab;
        public int AbilityLevel;

        public string AbilityName
        {
            get
            {
                if (AbilityPrefab != null)
                {
                    return AbilityPrefab.name;
                }
                return String.Empty;
            }
        }
        
        public AbilitySpec(GameObject abilityPrefab, int level = 0)
        {
            _abilityPrefab = abilityPrefab;
            AbilityLevel = level;
        }
        
        public bool IsValid()
        {
            return (AbilityPrefab!=null);
        }

        public AbilitySpecHandle MakeHandle()
        {
            return new AbilitySpecHandle(HashCode.Combine(AbilityName,AbilityLevel));
        }
    }
    public class AbilityActivationInfo
    {
        public AbilitySystemComponent Owner { get; private set; }
        public AbilitySpecHandle SpecHandle { get; private set; }
        public AbilityBase Ability { get; private set; }
        public GameplayTagContainer AbilityTags { get; private set; }
        public GameplayTagContainer AbilityBlockTags { get; private set; }
        public GameplayTagContainer AbilityCancelTags { get; private set; }
        public long ActivationCount { get; private set; } = 0;
        public InputAction AbilityInputAction;
        public readonly Dictionary<EAbilityEventType, Action> AbilityEvents = new Dictionary<EAbilityEventType, Action>();
        
        /** 쿨타임 */
        private float _lastActivateTime = 0.0f;
        private float _remain;
        public float CoolDownFactor = 0.0f;
        
        /// 어빌리티의 쿨타임 설정값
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
        
        /// 어빌리티의 남은 쿨타임
        public float CoolTimeRemaining
        {
            get
            {
                if (ActivationCount > 0 && Ability != null)
                {
                    _remain = Mathf.Max(0.0f, Ability.CoolDownDuration + CoolDownFactor - (Time.time - _lastActivateTime));
                    return _remain;
                }

                return 0.0f;
            }
            set
            {
                if (Ability != null)
                {
                    _remain = Mathf.Max(0.0f, value);
                }
            }
        }

        public bool IsInCoolTime => CoolTimeRemaining > 0.000001f;

        public AbilityActivationInfo(AbilitySystemComponent owner, AbilitySpecHandle specHandle, AbilityBase abilityInstance, InputAction inputAction = null)
        {
            Init(owner,specHandle,abilityInstance,inputAction);
        }
                
        public void Init(AbilitySystemComponent owner, AbilitySpecHandle specHandle, AbilityBase abilityInstance, InputAction inputAction = null)
        {
            Owner = owner;
            SpecHandle = specHandle;
            Ability = abilityInstance;
            AbilityTags = Ability.AbilityTags;
            AbilityBlockTags = Ability.BlockAbilityTags;
            AbilityCancelTags = Ability.CancelAbilityTags;
        }
        
        /// <summary>
        /// 어빌리티의 마지막 활성 시간을 갱신
        /// </summary>
        public void UpdateActivateTime()
        {
            _lastActivateTime = Time.time;
            _remain = CoolDownDuration;
            ActivationCount++;
        }
    }
    
    public struct AbilitySpecHandle
    {
        public int ID => _id;
        private int _id;
        public AbilitySpecHandle(int id = -1)
        {
            _id = id;
        }
        public override int GetHashCode()
        {
            return _id.GetHashCode();
        }
        public override bool Equals(object obj)
        {
            if (obj is AbilitySpecHandle other)
            {
                return _id == other._id;
            }
            return false;
        }
        public static bool operator ==(AbilitySpecHandle left, AbilitySpecHandle right)
        {
            return left.Equals(right);
        }
        public static bool operator !=(AbilitySpecHandle left, AbilitySpecHandle right)
        {
            return !(left == right);
        }
    }

}