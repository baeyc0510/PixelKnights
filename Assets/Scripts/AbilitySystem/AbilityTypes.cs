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
        
        public GameplayTagContainer _abilityTags;
        public GameplayTagContainer AbilityTags
        {
            get
            {
                if (!_initialized)
                {
                    Init();
                }

                return _abilityTags;
            }
        }

        private bool _initialized;
        
        public AbilitySpec(string abilityName, int level = 0)
        {
            _abilityName = abilityName;
            AbilityLevel = level;
            _abilityTags = null;
            _initialized = false;
        }
        
        public void Init(AbilityBase ability = null)
        {
            if (ability != null)
            {
                _abilityTags = ability.AbilityTags;    
            }
            else
            {
                List<AbilityBase> abilities = new List<AbilityBase>();
                Managers.ObjectManager.GetObjectsByName<AbilityBase>(AbilityName,abilities );
                if (abilities.Count > 0)
                {
                    _abilityTags = abilities[0].AbilityTags;
                }
            }
            _initialized = true;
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
}