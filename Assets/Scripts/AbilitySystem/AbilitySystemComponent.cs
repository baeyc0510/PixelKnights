/*
 * Class: AbilitySystemComponent
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: 캐릭터의 어빌리티 시스템을 관리
 */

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
        public Dictionary<AbilitySpec, List<AbilityBase>> ActivedAbilities;

        public void GiveAbility(AbilitySpec abilitySpec)
        {
            if (abilitySpec.AbilityName != null)
            {
                if (_grantedAbilities.ContainsKey(abilitySpec))
                {
                    return;
                }
                
                GameObject go = GameplayLibrary.Instantiate(abilitySpec.AbilityName);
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