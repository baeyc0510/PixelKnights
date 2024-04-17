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
using AbilitySystem.Effect;
using Character;
using UnityEngine;
using UnityEngine.InputSystem;
using Utils;
using Utils.GameplayTags;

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
            _owner = ownerCharacter;
        }
        
        // 어빌리티들의 Root, 게임오브젝트 파괴 시 함께 파괴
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
        // 어빌리티 이름을 통해 Spec을 찾기위한 Dictionary
        private Dictionary<string, List<AbilitySpec>> _abilityNameSpecMap = new Dictionary<string, List<AbilitySpec>>();
        // CustomEvent를 기다리는 콜백의 Dictionary
        private Dictionary<string, Action<CustomEvent>> _customEventHandles = new Dictionary<string, Action<CustomEvent>>();

        // AbilityNameSpecMap에 이름과 Spec을 등록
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
        
        /// <summary>
        ///  CustomEvent를 기다리는 콜백 등록
        /// </summary>
        /// <param name="eventName">이벤트의 이름</param>
        /// <param name="callback">콜백함수</param>
        /// <returns>등록 해제를 위한 콜백</returns>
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

        /// <summary>
        /// EventName을 기다리는 콜백에 CustomEvent를 Broadcast
        /// </summary>
        /// <param name="eventName">이벤트 이름</param>
        /// <param name="customEvent">발생한 이벤트 정보</param>
        public void BroadcastWaitEvents(string eventName, CustomEvent customEvent)
        {
            if (_customEventHandles.TryGetValue(eventName,out var value) && value != null)
            {
                value.Invoke(customEvent);
            }
        }
        
        /// <summary>
        /// 어빌리티를 부여함. 부여할 AbilitySpec을 목록에 추가
        /// </summary>
        /// <param name="abilitySpec">부여할 AbilitySpec</param>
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
        
        /// <summary>
        /// Spec에 해당하는 어빌리티가 부여되어 있다면 ActivationInfo를 반환
        /// </summary>
        public AbilityActivationInfo GetActivationInfo(AbilitySpec spec)
        {
            if (_grantedAbilities.TryGetValue(spec, out var activationInfo))
            {
                return activationInfo;
            }

            return null;
        }
        
        /// <summary>
        ///  활성 가능한 어빌리티 스펙일 경우 어빌리티를 활성화
        /// </summary>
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

        /// <summary>
        /// Tag를 통해 어빌리티를 활성화
        /// </summary>
        /// <param name="gameplayTag">활성을 원하는 어빌리티 태그</param>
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
        
        /// <summary>
        /// 어빌리티의 활성을 취소
        /// </summary>
        /// <param name="abilitySpec">취소를 원하는 어빌리티 스펙</param>
        /// <param name="instigator">취소를 유발시킨 유발자</param>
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
        
        /// <summary>
        /// Tag를 통해 어빌리티의 활성을 취소
        /// </summary>
        /// <param name="tags">취소를 원하는 어빌리티 태그</param>
        /// <param name="instigator">취소를 발생시킨 유발자</param>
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
        
        // 어빌리티 이름을통해 활성을 취소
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

        /// <summary>
        /// Tag에 해당하는 어빌리티를 활성화하고 InputPerformed의 CallbackContext를 전달
        /// </summary>
        /// <param name="abilityTag">어빌리티 태그</param>
        /// <param name="context">InputCallabackContext</param>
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
        
        
        /// <summary>
        /// Tag에 해당하는 어빌리티를 활성화하고 InputCanceled CallbackContext를 전달
        /// </summary>
        /// <param name="abilityTag">어빌리티 태그</param>
        /// <param name="context">InputCallabackContext</param>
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
        
        /// <summary>
        /// 어빌리티의 OnAbilityInputPerformed 델리게이트에 InputAction CallbackContext를 broadcast
        /// </summary>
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
        
        /// <summary>
        /// 어빌리티의 OnAbilityInputCanceled 델리게이트에 InputAction CallbackContext를 broadcast
        /// </summary>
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
        
        /// <summary>
        /// // 어빌리티 이름을 통해 grantedAbilities의 첫 번째로 발견되는 spec을 반환
        /// </summary>
        /// <param name="abilityName">찾을 AbiltyName</param>
        /// <returns>발견된 AbilitySpec, 검색에 실패한 경우 반환된 Spec의 AbilityName은 None이 된다.</returns>
        public AbilitySpec GetFirstSpecByName(string abilityName)
        {
            var found = _grantedAbilities.FirstOrDefault((ability => ability.Key.AbilityName == abilityName));
            if (!found.Equals(default(KeyValuePair<AbilitySpec,AbilityActivationInfo>)))
            {
                return found.Key;
            }

            return new AbilitySpec("None");
        }

        /// <summary>
        /// AbilitySpec에 해당하는 어빌리티가 활성 가능한 상태인지 확인
        /// </summary>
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

        /// <summary>
        /// AbilitySpec에 해당하는 어빌리티 객체를 활성 목록에서 제거
        /// </summary>
        public void RemoveActivedAbilityGameObject(AbilityBase abilityToRemove)
        {
            if (_activatedAbilities.TryGetValue(abilityToRemove.Spec,out HashSet<AbilityBase> outSet))
            {
                outSet.Remove(abilityToRemove);
            }
        }
        
        /// <summary>
        /// ASC에 특정태그가 부여되어 있는지 확인하여 반환
        /// </summary>
        public bool HasTag(EGameplayTag gameplayTag)
        {
            return _grantedTagStacks.TryGetValue(gameplayTag, out int stack) && stack > 0;
        }
        
        /// <summary>
        /// Block할 어빌리티 태그 스택을 증가, 해당 태그를 가진 어빌리티는 활성 불가능
        /// </summary>
        public void BlockAbilityTag(EGameplayTag gameplayTag)
        {
            IncreaseTagStack(_blockedAbilityStacks,gameplayTag);
        }
        /// <summary>
        /// Container에 있는 태그들의 Block 스택을 증가, 해당 태그를 가진 어빌리티는 활성 불가능
        /// </summary>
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
        /// <summary>
        /// Block된 어빌리티 태그 스택을 감소, 스택이 0이 될 경우 Block 해제
        /// </summary>
        public void EnableAbilityTag(EGameplayTag gameplayTag)
        {
            DecreaseTagStack(_blockedAbilityStacks,gameplayTag);
        }
        
        /// <summary>
        /// Block된 어빌리티 태그 스택을 감소, 스택이 0이 될 경우 Block 해제
        /// </summary>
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
        /// <summary>
        /// ASC에 태그 부여 및 스택 증가
        /// </summary>
        public void GrantTag(EGameplayTag gameplayTag)
        {
            IncreaseTagStack(_grantedTagStacks,gameplayTag);
        }
        /// <summary>
        /// ASC에 태그 부여 및 스택 증가
        /// </summary>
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
        
        /// <summary>
        /// 태그 스택 증가
        /// </summary>
        public void RemoveGrantedTag(EGameplayTag gameplayTag)
        {
            DecreaseTagStack(_grantedTagStacks,gameplayTag);
        }

        /// <summary>
        /// 태그 스택 감소
        /// </summary>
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
        
        // Tag스택 증가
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
        
        //Tag스택 감소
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

        private AttributeSet _attributeSet = null;
        private Dictionary<EffectHandle, EffectExecutionInfo> _appliedEffects = new Dictionary<EffectHandle, EffectExecutionInfo>();
        private int _effectCounter = 0;
        
        public EffectHandle ApplyEffect(EffectData effect, SceneObject source = null)
        {
            EffectExecutionInfo executionInfo = new EffectExecutionInfo(effect);
            
            if (effect.DurationPolicy == EEffectDurationPolicy.Instant)
            {
                ExecuteInstantEffect(effect);
            }
            else
            {
                EffectHandle handle = new EffectHandle(++_effectCounter);
                _appliedEffects.Add(handle,executionInfo);
            }

            return new EffectHandle(-1);
        }

        public void RemoveEffect(EffectHandle handle)
        {
            _appliedEffects.Remove(handle);
        }

        private void ExecuteInstantEffect(EffectData effectData)
        {
            foreach (var modifier in effectData.Modifiers)
            {
                Attribute attribute = _attributeSet.GetAttribute(modifier.AttributeDef);

                switch (modifier.ModifierOp)
                {
                    case EModifierOp.Add :
                        attribute.BaseValue += modifier.Magnitude;
                        attribute.CurrentValue += modifier.Magnitude;
                        break;
                    case EModifierOp.Multiply :
                        attribute.BaseValue *= modifier.Magnitude;
                        attribute.CurrentValue *= modifier.Magnitude;
                        break;
                }
            }
        }
        private void ExecuteEffect(EffectExecutionInfo executionInfo,EModifierOp modifierOp)
        {
            if (executionInfo.IsPeriodic)
            {
                if (executionInfo.LastExecutionTime + executionInfo.Period > Time.time)
                {
                    return;
                }
            }
            
            switch (modifierOp)
            {
                case EModifierOp.Add :
                    foreach (var modifier in executionInfo.AddModifiers)
                    {
                        Attribute attribute = _attributeSet.GetAttribute(modifier.AttributeDef);
                        
                        if (executionInfo.IsPeriodic)
                        {
                            attribute.BaseValue += modifier.Magnitude;
                        }
                        else
                        {
                            attribute.CurrentValue += modifier.Magnitude;
                        }
                    }
                    break;
                case EModifierOp.Multiply :
                    
                    foreach (var modifier in executionInfo.MultiplyModifiers)
                    {
                        Attribute attribute = _attributeSet.GetAttribute(modifier.AttributeDef);
                        
                        if (executionInfo.IsPeriodic)
                        {
                            attribute.BaseValue *= modifier.Magnitude;
                        }
                        else
                        {
                            attribute.CurrentValue *= modifier.Magnitude;
                        }
                    }
                    break;
            }
            
            executionInfo.UpdateExecutionTime();
        }
        
        public void UpdateEffects()
        {
            _attributeSet.InitAttributeCurrentValue();

            List<EffectHandle> finishedEffects = new List<EffectHandle>();
            
            foreach (var kvp in _appliedEffects)
            {
                EffectHandle handle = kvp.Key;
                EffectExecutionInfo executionInfo = kvp.Value;
                
                ExecuteEffect(executionInfo,EModifierOp.Add);
            }
            
            foreach (var kvp in _appliedEffects)
            {
                EffectHandle handle = kvp.Key;
                EffectExecutionInfo executionInfo = kvp.Value;
                
                ExecuteEffect(executionInfo,EModifierOp.Multiply);
                
                if (executionInfo.DurationPolicy == EEffectDurationPolicy.HasDuration)
                {
                    if (executionInfo.FirstExecutionTime + executionInfo.Duration >= Time.time)
                    {
                        finishedEffects.Add(handle);
                    }
                }
            }

            foreach (var handle in finishedEffects)
            {
                _appliedEffects.Remove(handle);
            }
        }

        protected virtual void Update()
        {
            UpdateEffects();
        }
    }
}