/*
 * Class: AbilitySystemComponent
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: 캐릭터의 어빌리티 시스템을 관리
 */

using System;
using System.Collections.Generic;
using System.Linq;
using AbilitySystem.Ability;
using Character;
using UnityEngine;
using UnityEngine.InputSystem;
using Utils;
using Utils.GameplayTags;

namespace AbilitySystem
{
    public class AbilitySystemComponent : MonoBehaviour
    {
        // AbilitySystemComponent가 비활성화 될 때는 활성화된 어빌리티 인스턴스도 삭제
        private void OnDestroy()
        {
            GameObject.Destroy(AbilityRoot);
        }

        private CharacterBase _owner;
        public CharacterBase OwnerCharacter
        {
            get { return _owner;}
        }
        
        public void Init(CharacterBase ownerCharacter)
        {
            _owner = ownerCharacter;
        }
        
        public GameObject AbilityRoot
        {
            get
            {
                GameObject root = gameObject.transform.Find($"{gameObject.name}_Abilities")?.gameObject;
                if (root == null)
                {
                    root = new GameObject { name =$"{gameObject.name}_Abilities"};
                    root.transform.SetParent(gameObject.transform);
                }
                return root;
            }
        }
        
        // 부여된 어빌리티 스펙 목록
        private Dictionary<AbilitySpec, AbilityActivationInfo> _grantedAbilities = new Dictionary<AbilitySpec, AbilityActivationInfo>();
        // 어빌리티 인스턴스 집합
        private Dictionary<AbilitySpec, HashSet<AbilityBase>> _activatedAbilities = new Dictionary<AbilitySpec, HashSet<AbilityBase>>();
        // ASC에 부여된 태그 스택
        private Dictionary<EGameplayTag, int> _grantedTagStacks = new Dictionary<EGameplayTag, int>();
        // 차단된 어빌리티 태그 스택
        private Dictionary<EGameplayTag, int> _blockedAbilityStacks = new Dictionary<EGameplayTag, int>();

        private Dictionary<string, List<AbilitySpec>> _abilityNameSpecMap = new Dictionary<string, List<AbilitySpec>>();
        
        private Dictionary<string, Action<CustomEvent>> _customEventHandles = new Dictionary<string, Action<CustomEvent>>();

        private void AddAbilitySpec(AbilitySpec abilitySpec)
        {
            string abilityName = abilitySpec.AbilityName;
            if (_abilityNameSpecMap.TryGetValue(abilityName, out List<AbilitySpec> specs))
            {
                specs.Add(abilitySpec);
            }
            else
            {
                List<AbilitySpec> newList = new List<AbilitySpec>();
                newList.Add(abilitySpec);
                _abilityNameSpecMap.TryAdd(abilityName, newList);
            }
        }
        
        public Action RegisterWaitEvent(string eventName, Action<CustomEvent> callback)
        {
            if (!_customEventHandles.ContainsKey(eventName))
            {
                _customEventHandles.Add(eventName,callback);
            }
            else
            {
                _customEventHandles[eventName] += callback;
            }

            return () =>
            {
                if (_customEventHandles.TryGetValue(eventName,out var existingCallback) && existingCallback != null)
                {
                    existingCallback -= callback;
                    if (existingCallback == null)
                    {
                        _customEventHandles.Remove(eventName);
                    }
                    else
                    {
                        _customEventHandles[eventName] = existingCallback;
                    }
                }
            };
        }

        public void BroadcastWaitEvents(string eventName, CustomEvent customEvent)
        {
            if (_customEventHandles.TryGetValue(eventName,out var value) && value != null)
            {
                value.Invoke(customEvent);
            }
        }
        
        // 부여할 AbilitySpec을 부여된 어빌리티 목록에 추가
        public void GiveAbility(AbilitySpec abilitySpec)
        {
            if (!string.IsNullOrEmpty(abilitySpec.AbilityName))
            {
                if (_grantedAbilities.ContainsKey(abilitySpec))
                {
                    return;
                }

                AbilityActivationInfo activationInfo = new AbilityActivationInfo();
                
                if (!activationInfo.Init(this, abilitySpec))
                {
                    return;
                }
                
                AddAbilitySpec(abilitySpec);
                _grantedAbilities.Add(abilitySpec,activationInfo);
                activationInfo.Ability.OnGrantedAbility(this, abilitySpec);
            }
        }
        
        // Spec에 해당하는 어빌리티가 부여되어 있다면 ActivationInfo를 반환
        public AbilityActivationInfo GetActivationInfo(AbilitySpec spec)
        {
            if (_grantedAbilities.TryGetValue(spec, out var activationInfo))
            {
                return activationInfo;
            }

            return null;
        }
        
        // 활성 가능한 어빌리티 스펙일 경우 어빌리티를 활성화
        public void ActivateAbility(AbilitySpec abilitySpec)
        {
            if (!IsActivatable(abilitySpec))
            {
                return;
            }
            
            //Activate Ability
            AbilityBase abilityToActive = _grantedAbilities[abilitySpec].Ability;
            _grantedAbilities[abilitySpec].UpdateActivateTime();
            
            if (!_activatedAbilities.ContainsKey(abilitySpec))
            {
                _activatedAbilities.Add(abilitySpec,new HashSet<AbilityBase>());
            }
            
            if (abilityToActive.InstancingPolicy == EAbilityInstancingPolicy.InstancePerCharacter)
            {
                if (_activatedAbilities.TryGetValue(abilitySpec, out HashSet<AbilityBase> outSet))
                {
                    outSet.Add(abilityToActive);
                    // 어빌리티 활성화
                    abilityToActive.ActivateAbility();
                }
            }
            else if (abilityToActive.InstancingPolicy == EAbilityInstancingPolicy.InstancePerActivation)
            {
                // 어빌리티 게임오브젝트 복제
                GameObject go = Instantiate(abilityToActive.gameObject);
                AbilityBase instance = go.GetComponent<AbilityBase>();
                
                if (instance != null)
                {
                    instance.Init(this,abilitySpec);
                    
                    if (_activatedAbilities.TryGetValue(abilitySpec, out HashSet<AbilityBase> outSet))
                    {
                        // 새로운 어빌리티 오브젝트 인스턴스 등록
                        outSet.Add(instance);
                        // 어빌리티 활성화
                        instance.ActivateAbility();
                    }
                }
            }
        }

        public void ActivateAbilityByTag(EGameplayTag gameplayTag)
        {
            foreach (var specAbilityPair in _grantedAbilities)
            {
                if (specAbilityPair.Value.AbilityTags.ContainsExact(gameplayTag))
                {
                    ActivateAbility(specAbilityPair.Key);
                }
            }
        }
        
        
        public void CancelAbility(AbilitySpec abilitySpec, SceneObject instigator = null)
        {
            if (_activatedAbilities.TryGetValue(abilitySpec,out HashSet<AbilityBase> outSet))
            {
                List<AbilityBase> abilitiesToCancel = new List<AbilityBase>();
                
                foreach (var abilityToCancel in outSet)
                {
                    abilitiesToCancel.Add(abilityToCancel);
                }
                
                for (int i = abilitiesToCancel.Count - 1; i >= 0; i--)
                {
                    abilitiesToCancel[i].CancelAbility(instigator);
                }
            }
        }

        public void CancelAbilityByTag(GameplayTagContainer tags, SceneObject instigator = null)
        {
            List<AbilitySpec> specsToCancel = new List<AbilitySpec>();
            
            foreach (var specAbilityPair in _grantedAbilities)
            {
                GameplayTagContainer abilityTags = specAbilityPair.Value.AbilityTags;
                
                if (abilityTags != null && abilityTags.MatchesAny(tags))
                {
                    specsToCancel.Add(specAbilityPair.Key);
                }
            }

            foreach (var spec in specsToCancel)
            {
                CancelAbility(spec,instigator);
            }
        }

        public void CancelAbilityByName(string abilityName, SceneObject instigator = null)
        {
            if (_abilityNameSpecMap.TryGetValue(abilityName, out var specs))
            {
                foreach (var spec in specs)
                {
                    CancelAbility(spec,instigator);
                }
            }
        }

        public void AbilityInputTagPressed(EGameplayTag abilityTag, InputAction.CallbackContext context)
        {
            foreach (var specAbilityPair in _grantedAbilities)
            {
                if (specAbilityPair.Value.AbilityTags.ContainsExact(abilityTag))
                {
                    ActivateAbility(specAbilityPair.Key);
                    AbilityInputPerformed(specAbilityPair.Key,context);
                }
            }
        }
        public void AbilityInputTagReleased(EGameplayTag abilityTag, InputAction.CallbackContext context)
        {
            foreach (var specAbilityPair in _grantedAbilities)
            {
                if (specAbilityPair.Value.AbilityTags.ContainsExact(abilityTag))
                {
                    AbilityInputCanceled(specAbilityPair.Key,context);
                }
            }
        }
        public void AbilityInputPerformed(AbilitySpec spec, InputAction.CallbackContext context)
        {
            if (_activatedAbilities.TryGetValue(spec, out var abilities))
            {
                List<AbilityBase> instances = abilities.ToList();
                for (int i = instances.Count-1; i >= 0; i--)
                {
                    instances[i].OnAbilityInputPerformed?.Invoke(context);
                }
            }
        }
        
        public void AbilityInputCanceled(AbilitySpec spec, InputAction.CallbackContext context)
        {
            if (_activatedAbilities.TryGetValue(spec, out var abilities))
            {
                List<AbilityBase> instances = abilities.ToList();
                for (int i = instances.Count-1; i >= 0; i--)
                {
                    instances[i].OnAbilityInputCanceled?.Invoke(context);
                }
            }
        }

        public AbilityCoolTimeInfo GetCoolTimeInfo(AbilitySpec spec)
        {
            AbilityCoolTimeInfo ret = new AbilityCoolTimeInfo();
            
            if (_grantedAbilities.TryGetValue(spec, out var activationInfo))
            {
                ret.ActivationInfo = activationInfo;
                ret.CoolDownDuration = activationInfo.Ability.CoolDownDuration;
                ret.CoolTimeRemaining = activationInfo.CoolTimeRemaining;
            }

            return ret;
        }

        // abilityName과 레벨로부터 AbiiltySpec을 만들어 반환
        public AbilitySpec MakeAbilitySpec(string abilityName, int level = 0)
        {
            AbilitySpec ret = new AbilitySpec(abilityName,level);
            return ret;
        }
        
        // 어빌리티 이름을 통해 grantedAbilities의 첫 번째로 발견되는 spec을 반환
        public AbilitySpec GetFirstSpecByName(string abilityName)
        {
            var found = _grantedAbilities.FirstOrDefault((ability => ability.Key.AbilityName == abilityName));
            if (!found.Equals(default(KeyValuePair<AbilitySpec,AbilityActivationInfo>)))
            {
                return found.Key;
            }

            return new AbilitySpec("None");
        }

        // AbilitySpec이 사용가능한 상태인지 확인
        public bool IsActivatable(AbilitySpec abilitySpec)
        {
            if (!_grantedAbilities.ContainsKey(abilitySpec))
            {
                return false;
            }

            GameplayTagContainer abilityTags = _grantedAbilities[abilitySpec].AbilityTags;
            
            foreach (EGameplayTag abilityTag in abilityTags.FamilyTags)
            {
                if (_blockedAbilityStacks.ContainsKey(abilityTag) && _blockedAbilityStacks[abilityTag] > 0)
                {
                    return false;
                }
            }

            if (_grantedAbilities[abilitySpec].CoolTimeRemaining > 0.000001f)
            {
                return false;
            }
            
            return true;
        }

        // AbilitySpec에 해당하는 어빌리티 객체를 목록에서 제거
        public void RemoveActivedAbilityGameObject(AbilityBase abilityToRemove)
        {
            if (_activatedAbilities.TryGetValue(abilityToRemove.Spec,out HashSet<AbilityBase> outSet))
            {
                outSet.Remove(abilityToRemove);
            }
        }
        
        // 특정태그가 부여되어 있는지 확인하여 반환
        public bool HasTag(EGameplayTag gameplayTag)
        {
            return _grantedTagStacks.TryGetValue(gameplayTag, out int stack) && stack > 0;
        }
        
        // Block할 어빌리티 태그 스택을 증가
        public void BlockAbilityTag(EGameplayTag gameplayTag)
        {
            IncreaseTagStack(_blockedAbilityStacks,gameplayTag);
        }

        public void BlockAbilityTag(GameplayTagContainer container)
        {
            if (container != null)
            {
                foreach (var gameplayTag in container.Tags)
                {
                    BlockAbilityTag(gameplayTag);
                }
            }
        }
        // Block된 어빌리티 태그 스택을 감소
        public void EnableAbilityTag(EGameplayTag gameplayTag)
        {
            DecreaseTagStack(_blockedAbilityStacks,gameplayTag);
        }
        public void EnableAbilityTag(GameplayTagContainer container)
        {
            if (container != null)
            {
                foreach (var gameplayTag in container.Tags)
                {
                    EnableAbilityTag(gameplayTag);
                }
            }
        }
        // 태그 부여 및 스택 증가
        public void GrantTag(EGameplayTag gameplayTag)
        {
            IncreaseTagStack(_grantedTagStacks,gameplayTag);
        }

        public void GrantTag(GameplayTagContainer container)
        {
            if (container != null)
            {
                foreach (var gameplayTag in container.Tags)
                {
                    GrantTag(gameplayTag);
                }
            }
        }
        
        // 태그 스택 감소
        public void RemoveGrantedTag(EGameplayTag gameplayTag)
        {
            DecreaseTagStack(_grantedTagStacks,gameplayTag);
        }

        public void RemoveGrantedTag(GameplayTagContainer container)
        {
            if (container != null)
            {
                foreach (var gameplayTag in container.Tags)
                {
                    RemoveGrantedTag(gameplayTag);
                }
            }
        }


        private void IncreaseTagStack(Dictionary<EGameplayTag, int> stacks, EGameplayTag gameplayTag)
        {
            if (stacks.ContainsKey(gameplayTag))
            {
                stacks[gameplayTag]++;
            }
            else
            {
                stacks.Add(gameplayTag,1);
            }
        }

        private void DecreaseTagStack(Dictionary<EGameplayTag, int> stacks, EGameplayTag gameplayTag)
        {
            if (stacks.ContainsKey(gameplayTag))
            {
                stacks[gameplayTag]--;
                if (stacks[gameplayTag] == 0)
                {
                    stacks.Remove(gameplayTag);
                }
            }
        }
        
    }
}