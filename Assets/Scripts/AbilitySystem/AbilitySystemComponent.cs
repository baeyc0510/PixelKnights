using System.Collections.Generic;
using Character;
using UnityEngine;

namespace AbilitySystem
{
    public class AbilitySystemComponent : MonoBehaviour
    {
        private CharacterBase _owner;
        public CharacterBase OwnerCharacter
        {
            get { return _owner;}
        }

        public void Init(CharacterBase ownerCharacter)
        {
            
        }

        private Dictionary<AbilitySpec, AbilityBase> _grantedAbilities;
        private Dictionary<AbilitySpec, AbilityBase> _activatableAbilities;
        public Dictionary<AbilitySpec, AbilityBase> ActivedAbilities;

        public void GiveAbility(AbilitySpec abilitySpec)
        {
            if (abilitySpec.AbilityPrefab != null)
            {
                if (_grantedAbilities.ContainsKey(abilitySpec))
                {
                    return;
                }
                
                GameObject go = GameObject.Instantiate(abilitySpec.AbilityPrefab);
                go.SetActive(false);
                AbilityBase instance = go.GetComponent<AbilityBase>();
                if (instance != null)
                {
                    instance.OnGrantedAbility(this,abilitySpec);
                    _grantedAbilities.Add(abilitySpec, instance);
                }
            }
        }
        public void ActivateAbility(AbilitySpec abilitySpec)
        {
            if (_activatableAbilities.ContainsKey(abilitySpec))
            {
                //Activate Ability
            }
        }
    }
}