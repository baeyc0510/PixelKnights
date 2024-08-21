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
using CustomEvents;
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
            get
            {
                if (_owner == null)
                {
                    _owner = gameObject.GetComponent<CharacterBase>();
                }

                return _owner;
            }
        }

        // 부여된 어빌리티 스펙 목록
        private readonly Dictionary<AbilitySpec, AbilityActivationInfo> _grantedAbilities = new Dictionary<AbilitySpec, AbilityActivationInfo>();
        // 어빌리티 인스턴스 집합
        private readonly Dictionary<AbilitySpec, HashSet<AbilityBase>> _activatedAbilities = new Dictionary<AbilitySpec, HashSet<AbilityBase>>();
        // ASC에 부여된 태그 스택
        private readonly Dictionary<EGameplayTag, int> _grantedTagStacks = new Dictionary<EGameplayTag, int>();
        // 차단된 어빌리티 태그 스택
        private readonly Dictionary<EGameplayTag, int> _blockedAbilityStacks = new Dictionary<EGameplayTag, int>();
        // CustomEvent를 기다리는 콜백의 Dictionary
        private readonly Dictionary<string, Action<CustomEvent>> _customEventHandles = new Dictionary<string, Action<CustomEvent>>();
        // Owner캐릭터의 AttributeSet
        private AttributeSet _attributeSet;

        public AttributeSet Attributes
        {
            get
            {
                if (_attributeSet == null)
                {
                    _attributeSet = gameObject.AddOrGetComponent<AttributeSet>();
                }

                return _attributeSet;
            }
        }
        // 현재 적용되어 있는 이펙트 목록
        private readonly Dictionary<EffectHandle, EffectExecutionInfo> _appliedEffects = new Dictionary<EffectHandle, EffectExecutionInfo>();
        // EffectHandle 생성용 카운터
        private int _effectCounter;
        
        // 어빌리티들의 Root, 게임오브젝트 파괴 시 함께 파괴
        public GameObject AbilityRoot
        {
            get
            {
                GameObject root = gameObject.transform.Find($"{gameObject.name}_Abilities")?.gameObject;
                if (root == null)
                {
                    GameObject go = gameObject;
                    root = new GameObject { name =$"{go.name}_Abilities"};
                    root.transform.SetParent(go.transform);
                }
                return root;
            }
        }

        public AttributeSet GetAttributeSet()
        {
            return Attributes;
        }
        
        /** ~ Start MonoBehaviour Interface */
        protected virtual void Update()
        {
            UpdateEffects();
        }
        
        /** ~ End MonoBehaviour Interface */
        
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
                if (_customEventHandles.TryGetValue(eventName,out Action<CustomEvent> existingCallback) && existingCallback != null)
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

        public Action RegisterWaitEvent(EEventNames eventName, Action<CustomEvent> callback)
        {
            return RegisterWaitEvent(eventName.ToString(), callback);
        }

        /// <summary>
        /// EventName을 기다리는 콜백에 CustomEvent를 Broadcast
        /// </summary>
        /// <param name="eventName">이벤트 이름</param>
        /// <param name="customEvent">발생한 이벤트 정보, null값 가능</param>
        public void NotifyEvent(string eventName, CustomEvent customEvent = null)
        {
            if (_customEventHandles.TryGetValue(eventName,out Action<CustomEvent> value) && value != null)
            {
                value.Invoke(customEvent);
            }
        }
        /// <summary>
        /// EventName을 기다리는 콜백에 CustomEvent를 Broadcast
        /// </summary>
        /// <param name="eventName">이벤트 이름</param>
        /// <param name="customEvent">발생한 이벤트 정보, null값 가능</param>
        public void NotifyEvent(EEventNames eventName, CustomEvent customEvent = null)
        {
            NotifyEvent(eventName.ToString(),customEvent);
        }
        /// <summary>
        /// CustomEvent의 eventName에 해당하는 이벤트를 Broadcast
        /// </summary>
        /// <param name="customEvent">발생한 이벤트 정보</param>
        public void NotifyEvent(CustomEvent customEvent)
        {
            if (customEvent == null || string.IsNullOrEmpty(customEvent.EventName))
            {
                return;
            }
            
            NotifyEvent(customEvent.EventName,customEvent);
        }

        
        /// <summary>
        /// 어빌리티를 부여함. 부여할 AbilitySpec을 목록에 추가
        /// </summary>
        /// <param name="abilitySpec">부여할 AbilitySpec</param>
        /// <param name="abilityGrantPolicy">어빌리티 부여 규칙</param>
        public void GiveAbility(AbilitySpec abilitySpec, EAbilityGrantPolicy abilityGrantPolicy = EAbilityGrantPolicy.GiveAbility)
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
                
                _grantedAbilities.Add(abilitySpec,activationInfo);
                activationInfo.Ability.OnGrantedAbility(this, abilitySpec,activationInfo);

                if (abilityGrantPolicy == EAbilityGrantPolicy.GiveAndActivateOnce)
                {
                    TryActivateAbility(abilitySpec);
                    _grantedAbilities.Remove(abilitySpec);
                    
                    AbilityBase ability = activationInfo.Ability;
                    if (ability != null && !ability.IsActived )
                    {
                        GameObject.Destroy(ability.gameObject);
                    }
                }
            }
        }
        
        /// <summary>
        /// Spec에 해당하는 어빌리티가 부여되어 있다면 ActivationInfo를 반환
        /// </summary>
        public AbilityActivationInfo GetActivationInfo(AbilitySpec spec)
        {
            if (_grantedAbilities.TryGetValue(spec, out AbilityActivationInfo activationInfo))
            {
                return activationInfo;
            }

            return null;
        }

        /// <summary>
        /// 어빌리티의 활성 시간을 갱신, Passive어빌리티의 경우 명시적으로 호출 필요
        /// </summary>
        public void UpdateActivateTime(AbilitySpec spec)
        {
            if (_grantedAbilities.TryGetValue(spec, out AbilityActivationInfo activationInfo))
            {
                activationInfo.UpdateActivateTime();
            }
        }
        
        /// <summary>
        /// 활성 가능한 어빌리티 스펙일 경우 어빌리티를 활성화
        /// </summary>
        /// <param name="abilitySpec">활성을 원하는 어빌리티 스펙</param>
        /// <returns>활성화 성공 여부</returns>
        public bool TryActivateAbility(AbilitySpec abilitySpec)
        {
            if (!IsActivatable(abilitySpec))
            {
                return false;
            }
            
            //Activate Ability
            AbilityBase abilityToActive = _grantedAbilities[abilitySpec].Ability;

            if (abilityToActive.AbilityType == EAbilityActivationType.Active)
            {
                UpdateActivateTime(abilitySpec);
            }
            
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
                    return abilityToActive.ActivateAbility();
                }
            }
            else if (abilityToActive.InstancingPolicy == EAbilityInstancingPolicy.InstancePerActivation)
            {
                // 어빌리티 게임오브젝트 복제
                GameObject go = Instantiate(abilityToActive.gameObject, AbilityRoot.transform, true);
                AbilityBase instance = go.GetComponent<AbilityBase>();
                
                if (instance != null)
                {
                    instance.Init(this,abilitySpec);
                    
                    if (_activatedAbilities.TryGetValue(abilitySpec, out HashSet<AbilityBase> outSet))
                    {
                        // 새로운 어빌리티 오브젝트 인스턴스 등록
                        outSet.Add(instance);
                        // 어빌리티 활성화
                        return instance.ActivateAbility();
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// Tag를 통해 어빌리티를 활성화
        /// </summary>
        /// <param name="gameplayTag">활성을 원하는 어빌리티 태그</param>
        public bool TryActivateAbilityByTag(EGameplayTag gameplayTag)
        {
            foreach ((AbilitySpec spec, AbilityActivationInfo activationInfo) in _grantedAbilities)
            {
                if (activationInfo.AbilityTags.MatchesExact(gameplayTag))
                {
                    return TryActivateAbility(spec);
                }
            }

            return false;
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
                
                foreach (AbilityBase abilityToCancel in outSet)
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
        /// Tag Container를 통해 어빌리티의 활성을 취소
        /// </summary>
        /// <param name="tags">취소를 원하는 어빌리티 태그 집합</param>
        /// <param name="instigator">취소를 발생시킨 유발자</param>
        public void CancelAbilityByTag(GameplayTagContainer tags, SceneObject instigator = null)
        {
            List<AbilitySpec> specsToCancel = new List<AbilitySpec>();
            
            foreach ((AbilitySpec spec, AbilityActivationInfo activationInfo) in _grantedAbilities)
            {
                GameplayTagContainer abilityTags = activationInfo.AbilityTags;
                
                if (abilityTags != null && abilityTags.OverlapsAny(tags))
                {
                    specsToCancel.Add(spec);
                }
            }

            foreach (AbilitySpec spec in specsToCancel)
            {
                CancelAbility(spec,instigator);
            }
        }
        /// <summary>
        /// Tag Container를 통해 어빌리티의 활성을 취소
        /// </summary>
        /// <param name="abilityTagToCancel">취소를 원하는 어빌리티 태그 집합</param>
        /// <param name="instigator">취소를 발생시킨 유발자</param>
        public void CancelAbilityByTag(EGameplayTag abilityTagToCancel, SceneObject instigator = null)
        {
            List<AbilitySpec> specsToCancel = new List<AbilitySpec>();
            
            foreach ((AbilitySpec spec, AbilityActivationInfo activationInfo) in _grantedAbilities)
            {
                GameplayTagContainer abilityTags = activationInfo.AbilityTags;
                
                if (abilityTags != null && abilityTags.MatchesAny(abilityTagToCancel))
                {
                    specsToCancel.Add(spec);
                }
            }

            foreach (AbilitySpec spec in specsToCancel)
            {
                CancelAbility(spec,instigator);
            }
        }

        /// <summary>
        /// Tag에 해당하는 어빌리티를 활성화하고 InputPerformed의 CallbackContext를 전달
        /// </summary>
        /// <param name="abilityTag">어빌리티 태그</param>
        /// <param name="context">InputCallbackContext</param>
        public void AbilityInputTagPressed(EGameplayTag abilityTag, InputAction.CallbackContext context)
        {
            foreach ((AbilitySpec spec, AbilityActivationInfo activationInfo) in _grantedAbilities)
            {
                if (activationInfo.AbilityTags.MatchesExact(abilityTag))
                {
                    TryActivateAbility(spec);
                    AbilityInputPerformed(spec,context);
                }
            }
        }
        
        
        /// <summary>
        /// Tag에 해당하는 어빌리티를 활성화하고 InputCanceled CallbackContext를 전달
        /// </summary>
        /// <param name="abilityTag">어빌리티 태그</param>
        /// <param name="context">InputCallbackContext</param>
        public void AbilityInputTagReleased(EGameplayTag abilityTag, InputAction.CallbackContext context)
        {
            foreach ((AbilitySpec spec, AbilityActivationInfo activationInfo) in _grantedAbilities)
            {
                if (activationInfo.AbilityTags.MatchesExact(abilityTag))
                {
                    AbilityInputCanceled(spec,context);
                }
            }
        }
        
        /// <summary>
        /// 어빌리티의 OnAbilityInputPerformed 델리게이트에 InputAction CallbackContext를 broadcast
        /// </summary>
        public void AbilityInputPerformed(AbilitySpec spec, InputAction.CallbackContext context)
        {
            if (!_activatedAbilities.TryGetValue(spec, out HashSet<AbilityBase> abilities))
            {
                return;
            }

            List<AbilityBase> instances = abilities.ToList();
            for (int i = instances.Count-1; i >= 0; i--)
            {
                instances[i].OnAbilityInputPerformed?.Invoke(context);
            }
        }
        
        /// <summary>
        /// 어빌리티의 OnAbilityInputCanceled 델리게이트에 InputAction CallbackContext를 broadcast
        /// </summary>
        public void AbilityInputCanceled(AbilitySpec spec, InputAction.CallbackContext context)
        {
            if (!_activatedAbilities.TryGetValue(spec, out HashSet<AbilityBase> abilities))
            {
                return;
            }

            List<AbilityBase> instances = abilities.ToList();
            for (int i = instances.Count-1; i >= 0; i--)
            {
                instances[i].OnAbilityInputCanceled?.Invoke(context);
            }
        }
        
        /// <summary>
        /// // 어빌리티 이름을 통해 grantedAbilities의 첫 번째로 발견되는 spec을 반환
        /// </summary>
        /// <param name="abilityName">찾을 AbiltyName</param>
        /// <returns>발견된 AbilitySpec, 검색에 실패한 경우 반환된 Spec의 AbilityName은 Null String이 된다.</returns>
        public AbilitySpec GetFirstSpecByName(string abilityName)
        {
            KeyValuePair<AbilitySpec, AbilityActivationInfo> found = _grantedAbilities.FirstOrDefault((ability => ability.Key.AbilityName == abilityName));
            return !found.Equals(default(KeyValuePair<AbilitySpec,AbilityActivationInfo>)) ? found.Key : new AbilitySpec();
        }

        /// <summary>
        /// // 어빌리티 태그를 통해 grantedAbilities의 첫 번째로 발견되는 spec을 반환
        /// </summary>
        /// <param name="gameplayTag">tag to find</param>
        /// <returns>발견된 AbilitySpec, 검색에 실패한 경우 반환된 Spec의 AbilityName은 Null String이 된다.</returns>
        public AbilitySpec GetFirstSpecByTag(EGameplayTag gameplayTag)
        {
            KeyValuePair<AbilitySpec, AbilityActivationInfo> found = _grantedAbilities.FirstOrDefault((ability => ability.Value.AbilityTags.MatchesExact(gameplayTag)));
            return !found.Equals(default(KeyValuePair<AbilitySpec,AbilityActivationInfo>)) ? found.Key : new AbilitySpec();
        }

        /// <summary>
        /// 어빌리티 스펙이 부여되어 있는지 확인하여 반환
        /// </summary>
        public bool HasAbility(AbilitySpec spec)
        {
            return _grantedAbilities.ContainsKey(spec);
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
        /// 부여된 어빌리티를 회수하고 해당 어빌리티의 AbilityActivaionInfo를 반환
        /// </summary>
        /// <param name="spec">회수할 어빌리티 스펙</param>
        /// <returns>회수된 어빌리티의 ActivationInfo</returns>
        public AbilityActivationInfo RetrieveAbility(AbilitySpec spec)
        {
            if (!_grantedAbilities.TryGetValue(spec, out AbilityActivationInfo activationInfo))
            {
                return null;
            }

            _grantedAbilities.Remove(spec);
            return activationInfo;

        }
        
        /// <summary>
        /// AbilitySpec에 해당하는 어빌리티 객체를 활성 목록에서 제거
        /// </summary>
        public void RemoveActiveAbilityGameObject(AbilityBase abilityToRemove)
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
            if (_grantedTagStacks.TryGetValue(gameplayTag, out int stack) && stack > 0)
            {
                return true;
            }
            
            bool hasTag = false;
            var classType = Managers.GameplayTags.FromEnum(gameplayTag);
            
            foreach (var child in classType.Childs)
            {
                if (_grantedTagStacks.TryGetValue(child, out int childStack) && childStack > 0)
                {
                    hasTag = true;
                    break;
                }
            }
            
            return hasTag;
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
                foreach (EGameplayTag gameplayTag in container.Tags)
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
                foreach (EGameplayTag gameplayTag in container.Tags)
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
                foreach (EGameplayTag gameplayTag in container.Tags)
                {
                    GrantTag(gameplayTag);
                }
            }
        }
        
        /// <summary>
        /// Granted 태그 스택 감소
        /// </summary>
        public void RemoveGrantedTag(EGameplayTag gameplayTag)
        {
            DecreaseTagStack(_grantedTagStacks,gameplayTag);
            
            GameplayTag classType = Managers.GameplayTags.FromEnum(gameplayTag);
            foreach (EGameplayTag childTag in classType.Childs)
            {
                DecreaseTagStack(_grantedTagStacks,childTag);
            }
        }

        /// <summary>
        /// Granted 태그 스택 감소
        /// </summary>
        public void RemoveGrantedTag(GameplayTagContainer container)
        {
            if (container != null)
            {
                foreach (EGameplayTag gameplayTag in container.Tags)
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


        /// <summary>
        /// ASC의 OwnerCharacter에게 이펙트를 적용한다.
        /// </summary>
        /// <param name="effect">Effect Data to apply</param>
        /// <param name="source">Who wants to apply effect to this ASC</param>
        /// <returns>Effect Handle</returns>
        public EffectHandle ApplyEffect(EffectData effect, SceneObject source = null)
        {
            EffectExecutionInfo executionInfo = new EffectExecutionInfo(effect);
            
            if (effect == null)
            {
                return new EffectHandle(-1);
            }
            
            if (effect.DurationPolicy == EEffectDurationPolicy.Instant)
            {
                ExecuteInstantEffect(effect);
            }
            else
            {
                EffectHandle handle = new EffectHandle(++_effectCounter);
                _appliedEffects.Add(handle,executionInfo);
                
                foreach (EGameplayTag tagToGrant in effect.TagsToGrant)
                {
                    GrantTag(tagToGrant);
                }

                if (executionInfo.IsPeriodic && executionInfo.ExecutePeriodicOnApplication)
                {
                    executionInfo.UpdateExecutionTime();
                }
                UpdateEffects();
                return handle;
            }

            return new EffectHandle(-1);
        }

        /// <summary>
        /// EffectHandle을 통해 적용된 이펙트 목록에서 이펙트를 제거한다. 
        /// </summary>
        /// <param name="handle">EffectHandle of applied effect data to remove</param>
        public void RemoveEffect(EffectHandle handle)
        {
            if (_appliedEffects.TryGetValue(handle, out EffectExecutionInfo effect))
            {
                foreach (EGameplayTag tagToRelease in effect.Data.TagsToGrant)
                {
                    RemoveGrantedTag(tagToRelease);
                }
            }
            _appliedEffects.Remove(handle);
        }

        /// <summary>
        /// 이펙트 적용(갱신)시 호출할 콜백을 등록
        /// </summary>
        /// <param name="handle">콜백을 등록 하려는 이펙트의 핸들</param>
        /// <param name="callback">콜백</param>
        public void BindCallbackToEffectExecute(EffectHandle handle, EffectExecutionInfo.OnEffectExecuteSignature callback)
        {
            if (_appliedEffects.TryGetValue(handle, out EffectExecutionInfo executionInfo))
            {
                executionInfo.OnEffectExecute += callback;
            }
        }
        
        // Instant타입 이펙트의 효과를 적용
        private void ExecuteInstantEffect(EffectData effectData)
        {
            foreach (EffectModifier modifier in effectData.Modifiers)
            {
                Attribute attribute = Attributes.GetAttribute(modifier.AttributeDef);

                switch (modifier.ModifierOp)
                {
                    case EModifierOp.Add :
                        attribute.BaseValue += modifier.GetMagnitude(Attributes);
                        attribute.CurrentValue += modifier.GetMagnitude(Attributes);
                        break;
                    case EModifierOp.Multiply :
                        attribute.BaseValue *= modifier.GetMagnitude(Attributes);
                        attribute.CurrentValue *= modifier.GetMagnitude(Attributes);
                        break;
                    case EModifierOp.Override :
                        attribute.BaseValue = modifier.GetMagnitude(Attributes);
                        attribute.CurrentValue = modifier.GetMagnitude(Attributes);
                        break;
                }
            }
            Attributes.UpdateAttributeCurrentValue();
        }
        // HasDuration과 Infinite타입 이펙트를 적용시킴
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
                    foreach (EffectModifier modifier in executionInfo.AddModifiers)
                    {
                        Attribute attribute = Attributes.GetAttribute(modifier.AttributeDef);
                        
                        if (executionInfo.IsPeriodic)
                        {
                            attribute.BaseValue += modifier.GetMagnitude(Attributes);
                        }
                        else
                        {
                            attribute.CurrentValue += modifier.GetMagnitude(Attributes);
                        }
                        
                        executionInfo.OnEffectExecute?.Invoke(modifier);
                    }
                    break;
                case EModifierOp.Multiply :
                    
                    foreach (EffectModifier modifier in executionInfo.MultiplyModifiers)
                    {
                        Attribute attribute = Attributes.GetAttribute(modifier.AttributeDef);
                        
                        if (executionInfo.IsPeriodic)
                        {
                            attribute.BaseValue *= modifier.GetMagnitude(Attributes);
                        }
                        else
                        {
                            attribute.CurrentValue *= modifier.GetMagnitude(Attributes);
                        }
                        
                        executionInfo.OnEffectExecute?.Invoke(modifier);
                    }
                    break;
                case EModifierOp.Override :
                    
                    foreach (EffectModifier modifier in executionInfo.OverrideModifiers)
                    {
                        Attribute attribute = Attributes.GetAttribute(modifier.AttributeDef);
                        
                        if (executionInfo.IsPeriodic)
                        {
                            attribute.BaseValue = modifier.GetMagnitude(Attributes);
                        }
                        else
                        {
                            attribute.CurrentValue = modifier.GetMagnitude(Attributes);
                        }
                        
                        executionInfo.OnEffectExecute?.Invoke(modifier);
                    }
                    break;
            }
            
            executionInfo.UpdateExecutionTime();
        }

        // 지속시간이 끝난 이펙트 목록
        private List<EffectHandle> _effectsToFinish = new List<EffectHandle>();
        
        // 이펙트를 적용하고 적용시간을 갱신
        private void ProcessEffects(EModifierOp op, bool checkDuration = false)
        {
            foreach ((EffectHandle handle, EffectExecutionInfo executionInfo) in _appliedEffects)
            {
                ExecuteEffect(executionInfo,op);
                
                if (checkDuration && executionInfo.DurationPolicy == EEffectDurationPolicy.HasDuration)
                {
                    if (executionInfo.FirstExecutionTime + executionInfo.Duration <= Time.time)
                    {
                        _effectsToFinish.Add(handle);
                    }
                }
            }

            if (checkDuration)
            {
                foreach (EffectHandle handle in _effectsToFinish)
                {
                    RemoveEffect(handle);
                }
                _effectsToFinish.Clear();
            }
        }
        
        // 매 프레임 등록되어 있는 이펙트 효과를 적용하고 적용 시간 갱신
        public void UpdateEffects()
        {
            Attributes.InitAttributeCurrentValue();

            ProcessEffects(EModifierOp.Add);
            ProcessEffects(EModifierOp.Multiply);
            ProcessEffects(EModifierOp.Override,true);
            
            Attributes.UpdateAttributeCurrentValue();
        }

        /// <summary>
        /// AbilityTag에 해당하는 어빌리티 활성화시 callback을 실행
        /// </summary>
        /// <param name="abilityTag">target ability</param>
        /// <param name="callback">callback function</param>
        /// <returns>release handle</returns>
        public Action WaitOnActivateAbility(EGameplayTag abilityTag, Action callback)
        {
            return RegisterWaitEvent(EEventNames.OnActivateAbility, (evt)
                =>
            {
                InvokeAbilityEventCallback(evt, abilityTag, callback);
            });
        }
        /// <summary>
        /// AbilityTag에 해당하는 어빌리티 종료시 callback을 실행
        /// </summary>
        /// <param name="abilityTag">target ability</param>
        /// <param name="callback">callback function</param>
        /// <returns>release handle</returns>
        public Action WaitOnEndAbility(EGameplayTag abilityTag, Action callback)
        {
            return RegisterWaitEvent(EEventNames.OnEndAbility, (evt)
                =>
            {
                InvokeAbilityEventCallback(evt, abilityTag, callback);
            });
        }
        /// <summary>
        /// AbilityTag에 해당하는 어빌리티 취소시 callback을 실행
        /// </summary>
        /// <param name="abilityTag">target ability</param>
        /// <param name="callback">callback function</param>
        /// <returns>release handle</returns>
        public Action WaitOnCancelAbility(EGameplayTag abilityTag, Action callback)
        {
            return RegisterWaitEvent(EEventNames.OnCancelAbility, (evt)
                =>
            {
                InvokeAbilityEventCallback(evt, abilityTag, callback);
            });
        }
        
        private void InvokeAbilityEventCallback(CustomEvent evt, EGameplayTag abilityTag, Action callback)
        {
            if (evt is AbilityEvent abilityEvent)
            {
                if (abilityEvent.AbilityTags.MatchesExact(abilityTag))
                {
                    callback?.Invoke();
                }
            }
        }
    }
}