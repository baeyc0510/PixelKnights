/*
 * Class: AbilitySystemComponent
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: 캐릭터의 어빌리티 시스템을 관리
 */

using Character.Player;
using System;
using System.Collections.Generic;
using System.Linq;
using GameplayTagSystem;
using GameplayTagSystem.Event;
using Scene;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AbilitySystem
{
    public class AbilitySystemComponent : MonoBehaviour
    {
        // 부여된 어빌리티 스펙
        private Dictionary<AbilitySpecHandle, AbilitySpec> _grantedAbilities = new Dictionary<AbilitySpecHandle, AbilitySpec>();
        // 부여된 어빌리티 활성 정보
        private Dictionary<AbilitySpecHandle, AbilityActivationInfo> _activationInfos = new Dictionary<AbilitySpecHandle, AbilityActivationInfo>();
        // 어빌리티 인스턴스 목록
        private Dictionary<AbilitySpecHandle, HashSet<AbilityBase>> _activatedAbilities = new Dictionary<AbilitySpecHandle, HashSet<AbilityBase>>();
        // 현재 적용되어 있는 이펙트 목록
        private Dictionary<EffectHandle, EffectExecutionInfo> _appliedEffects = new Dictionary<EffectHandle, EffectExecutionInfo>();
        // EffectHandle 생성용 카운터
        private int _effectCounter;
        // ASC에 부여된 태그 스택
        private GameplayTagStack _grantedTagStacks = new GameplayTagStack();
        // 차단된 어빌리티 태그 스택
        private GameplayTagStack _blockedAbilityStacks = new GameplayTagStack();
        // 컴포넌트 소유 Owner
        private IAbilitySystemInterface _owner;
        // Owner의 AttributeSet
        private AttributeSetComponent _attributeSet;
        
        // Effects
        private List<EffectHandle> _effectsToRemove = new List<EffectHandle>();
        private Coroutine _effectCoroutine;
        private float _minInterval = 0.0f;
        private bool _hasPeriodic = false;
        
        public IAbilitySystemInterface Owner
        {
            get
            {
                if (_owner == null)
                {
                    _owner = gameObject.GetComponent<IAbilitySystemInterface>();
                }
                return _owner;
            }
        }
        
        public AttributeSetComponent AttributeSet
        {
            get
            {
                if (_attributeSet == null)
                {
                    _attributeSet = Owner?.GetAttributeSet();
                }

                return _attributeSet;
            }
        }
        
        // 어빌리티들의 Root, 게임오브젝트 파괴 시 함께 파괴
        protected Transform AbilityRoot
        {
            get
            {
                Transform root = gameObject.transform.Find($"{gameObject.name}_Abilities");
                
                if (root == null)
                {
                    GameObject newGameObject = new GameObject { name =$"{gameObject.name}_Abilities"};
                    root = newGameObject.transform;
                    root.SetParent(gameObject.transform);
                }
                return root;
            }
        }

        /** MonoBehaviour Interface **/
        #region MonoBehaviour
        protected void Awake()
        {
            _owner = gameObject.GetComponent<IAbilitySystemInterface>();
            _attributeSet = _owner?.GetAttributeSet();
        }

        protected virtual void Start()
        {
            Debug.Assert(Owner != null, $"AbilitySystemComponent's owner must have IAbilitySystemInterface. GameObject : {gameObject.name}");
            Debug.Assert(AttributeSet != null, $"There's no valid AttributeSet. GameObject : {gameObject.name}");
        }

        protected virtual void Update()
        {
            UpdateEffectCoroutine();
        }
        #endregion
        
        /** ASC Intefaces **/
        
        /* Ability */
        #region Ability
        /// <summary>
        /// 어빌리티를 부여함. 부여할 AbilitySpec을 목록에 추가
        /// </summary>
        public AbilitySpecHandle GiveAbility(AbilitySpec abilitySpec,  EAbilityGrantPolicy abilityGrantPolicy = EAbilityGrantPolicy.GiveAbility, InputAction inputAction = null)
        {
            if (!abilitySpec.IsValid())
            {
                return new AbilitySpecHandle();
            }
            
            AbilitySpecHandle specHandle = abilitySpec.MakeHandle();
            
            if (_grantedAbilities.ContainsKey(specHandle))
            {
                return specHandle;
            }
            
            AbilityBase abilityInstance = CreateAbilityInstance(abilitySpec);
            AbilityActivationInfo activationInfo = new AbilityActivationInfo(this,specHandle,abilityInstance,inputAction);
            
            AddAbility(specHandle,abilitySpec,activationInfo);
            abilityInstance.OnGrantedAbility(activationInfo);

            // Passive는 자동 활성화되므로 활성 시간 갱신
            if (abilityInstance.AbilityType == EAbilityActivationType.Passive)
            {
                activationInfo.UpdateActivateTime();
            }
            
            // GiveAndActivateOnce면 한 번 활성화한 후 granted 목록에서 삭제
            if (abilityGrantPolicy == EAbilityGrantPolicy.GiveAndActivateOnce)
            {
                TryActivateAbility(specHandle);
                _grantedAbilities.Remove(specHandle);
                return new AbilitySpecHandle();
            }

            return specHandle;
        }

        /// <summary>
        /// 부여된 AbilitySpec 반환
        /// </summary>
        public AbilitySpec GetSpecFromHandle(AbilitySpecHandle handle)
        {
            return _grantedAbilities.GetValueOrDefault(handle, null);
        }

        public List<AbilitySpecHandle> GetSpecHandlesByTag(GameplayTag abilityTag)
        {
            List<AbilitySpecHandle> handles = new List<AbilitySpecHandle>();
            var infos = _activationInfos.Values.Where((info => info.AbilityTags.HasTag(abilityTag)));
            foreach (var info in infos)
            {
                handles.Add(info.SpecHandle);
            }

            return handles;
        }
        
        /// <summary>
        /// 부여된 ActivationInfo를 반환
        /// </summary>
        public AbilityActivationInfo GetActivationInfo(AbilitySpecHandle handle)
        {
            return _activationInfos.GetValueOrDefault(handle, null);
        }
        
        private AbilityBase CreateAbilityInstance(AbilitySpec specToCreate, InputAction inputAction = null)
        {
            GameObject go = Instantiate(specToCreate.AbilityPrefab, AbilityRoot);
            AbilityBase instance = go.GetComponent<AbilityBase>();
            
            if (instance == null)
            {
                Destroy(go);
                return null;
                
            }
            
            return instance;
        }
        
        private void AddAbility(AbilitySpecHandle handle, AbilitySpec spec,AbilityActivationInfo activationInfo)
        {
            _grantedAbilities.Add(handle,spec);
            _activationInfos.Add(handle,activationInfo);
        }
        
        // 어빌리티의 활성 시간을 갱신
        private void UpdateActivateTime(AbilitySpecHandle specHandle)
        {
            if (!_activationInfos.TryGetValue(specHandle, out AbilityActivationInfo activationInfo))
            {
                return;
            }
            activationInfo.UpdateActivateTime();
        }
        
        /// <summary>
        /// 어빌리티를 활성화하를 시도하고 성공 여부 반환
        /// </summary>
        public bool TryActivateAbility(AbilitySpecHandle specHandle)
        {
            if (!IsActivatable(specHandle))
            {
                return false;
            }
            
            AbilityBase abilityToActive = _activationInfos[specHandle].Ability;
            
            if (abilityToActive.AbilityType == EAbilityActivationType.Active)
            {
                UpdateActivateTime(specHandle);
            }
            
            if (!_activatedAbilities.ContainsKey(specHandle))
            {
                _activatedAbilities.Add(specHandle,new HashSet<AbilityBase>());
            }
            
            if (abilityToActive.InstancingPolicy == EAbilityInstancingPolicy.InstancePerActivation)
            {
                // 새로운 어빌리티 게임오브젝트 생성 
                AbilityBase newInstance = CreateAbilityInstance(abilityToActive.Spec);
                newInstance.Init(GetActivationInfo(specHandle));

                abilityToActive = newInstance;
            }

            _activatedAbilities[specHandle].Add(abilityToActive);
            return abilityToActive.ActivateAbility();
        }

        /// <summary>
        /// Tag를 통해 어빌리티를 활성화
        /// </summary>
        public bool TryActivateAbilityByTag(GameplayTag gameplayTag)
        {
            foreach ((AbilitySpecHandle specHandle, AbilityActivationInfo activationInfo) in _activationInfos)
            {
                if (activationInfo.AbilityTags.HasTagExact(gameplayTag))
                {
                    return TryActivateAbility(specHandle);
                }
            }
            return false;
        }
        
        /// <summary>
        /// 어빌리티의 활성을 취소
        /// </summary>
        public void CancelAbility(AbilitySpecHandle specHandleToCancel, MonoBehaviour instigator = null)
        {
            if (!_activatedAbilities.TryGetValue(specHandleToCancel, out HashSet<AbilityBase> abilities))
            {
                return;
            }

            List<AbilityBase> abilitiesToCancel = new List<AbilityBase>(abilities);
                
            for (int i = abilitiesToCancel.Count - 1; i >= 0; i--)
            {
                abilitiesToCancel[i].CancelAbility(instigator);
            }
        }
        
        /// <summary>
        /// Tag Container를 통해 어빌리티의 활성을 취소
        /// </summary>
        public void CancelAbilityByTag(GameplayTagContainer tags, MonoBehaviour instigator = null)
        {
            List<AbilitySpecHandle> handlesToCancel = new List<AbilitySpecHandle>();
            
            foreach ((AbilitySpecHandle specHandle, AbilityActivationInfo activationInfo) in _activationInfos)
            {
                GameplayTagContainer abilityTags = activationInfo.AbilityTags;
                
                if (tags.OverlapsAny(abilityTags))
                {
                    handlesToCancel.Add(specHandle);
                }
            }

            foreach (AbilitySpecHandle handle in handlesToCancel)
            {
                CancelAbility(handle,instigator);
            }
        }
        
        /// <summary>
        /// Tag를 통해 어빌리티의 활성을 취소
        /// </summary>
        public void CancelAbilityByTag(GameplayTag abilityTagToCancel, MonoBehaviour instigator = null)
        {
            List<AbilitySpecHandle> handlesToCancel = new List<AbilitySpecHandle>();
            
            foreach ((AbilitySpecHandle specHandle, AbilityActivationInfo activationInfo) in _activationInfos)
            {
                GameplayTagContainer abilityTags = activationInfo.AbilityTags;
                
                if (abilityTags != null && abilityTags.HasTag(abilityTagToCancel))
                {
                    handlesToCancel.Add(specHandle);
                }
            }

            foreach (AbilitySpecHandle handle in handlesToCancel)
            {
                CancelAbility(handle,instigator);
            }
        }

        
        /// <summary>
        /// 어빌리티의 OnAbilityInputPerformed 델리게이트에 InputAction CallbackContext를 broadcast
        /// </summary>
        public void AbilityInputPerformed(AbilitySpecHandle specHandle, InputAction.CallbackContext context)
        {
            if (!_activatedAbilities.TryGetValue(specHandle, out HashSet<AbilityBase> abilities))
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
        public void AbilityInputCanceled(AbilitySpecHandle specHandle, InputAction.CallbackContext context)
        {
            if (!_activatedAbilities.TryGetValue(specHandle, out HashSet<AbilityBase> abilities))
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
        /// // 어빌리티 태그를 통해 grantedAbilities의 첫 번째로 발견되는 spec을 반환
        /// </summary>
        public AbilitySpec GetFirstSpecByTag(GameplayTag gameplayTag)
        {
            return GetSpecFromHandle(GetFirstSpecHandleByTag(gameplayTag));
        }

        public AbilitySpecHandle GetFirstSpecHandleByTag(GameplayTag gameplayTag)
        {
            foreach (var activationInfo in _activationInfos.Values)
            {
                
                if (activationInfo.AbilityTags.HasTagExact(gameplayTag))
                    return activationInfo.SpecHandle;
            }

            return new AbilitySpecHandle(-444);
        }

        /// <summary>
        /// 어빌리티 스펙이 부여되어 있는지 확인하여 반환
        /// </summary>
        public bool HasAbility(AbilitySpecHandle spec)
        {
            return _grantedAbilities.ContainsKey(spec);
        }
        
        /// <summary>
        /// AbilitySpec에 해당하는 어빌리티가 활성 가능한 상태인지 확인
        /// </summary>
        public bool IsActivatable(AbilitySpecHandle specHandle)
        {
            if (!HasAbility(specHandle))
            {
                return false;
            }
            
            if (IsAbilityBlocked(specHandle))
            {
                return false;
            }
            
            AbilityActivationInfo activationInfo = _activationInfos[specHandle];
            return !activationInfo.IsInCoolTime;
        }

        public bool IsAbilityBlocked(AbilitySpecHandle specHandle)
        {
            if (!_activationInfos.TryGetValue(specHandle, out var activationInfo))
            {
                return false;
            }

            return _blockedAbilityStacks.OverlapsAny(activationInfo.AbilityTags);
        }
        
        /// <summary>
        /// 어빌리티 객체를 활성 목록에서 제거
        /// </summary>
        public void RemoveFromActivatedAbilities(AbilityBase abilityToRemove)
        {
            if (!_activatedAbilities.TryGetValue(abilityToRemove.ActivationInfo.SpecHandle, out HashSet<AbilityBase> abilities))
            {
                return;
            }

            abilities.Remove(abilityToRemove);
        }
        #endregion
        /* GameplayTags */
        #region GameplayTags 
        /// <summary>
        /// ASC에 특정태그가 부여되어 있는지 확인하여 반환
        /// </summary>
        public bool HasTag(GameplayTag gameplayTag)
        {
            return _grantedTagStacks.HasTag(gameplayTag);
        }
        
        /// <summary>
        /// Block할 어빌리티 태그 스택을 증가, 해당 태그를 가진 어빌리티는 활성 불가능
        /// </summary>
        public void BlockAbilityTag(GameplayTag gameplayTag)
        {
            _blockedAbilityStacks.AddTag(gameplayTag);
        }
        
        /// <summary>
        /// Container에 있는 태그들의 Block 스택을 증가, 해당 태그를 가진 어빌리티는 활성 불가능
        /// </summary>
        public void BlockAbilityTag(GameplayTagContainer container)
        {
            if (container == null)
            {
                return;
            }
            
            foreach (GameplayTag gameplayTag in container.Tags)
            {
                BlockAbilityTag(gameplayTag);
            }
        }
        
        /// <summary>
        /// Block된 어빌리티 태그 스택을 감소, 스택이 0이 될 경우 Block 해제
        /// </summary>
        public void EnableAbilityTag(GameplayTag gameplayTag)
        {
            _blockedAbilityStacks.RemoveTag(gameplayTag);
        }
        
        /// <summary>
        /// Block된 어빌리티 태그 스택을 감소, 스택이 0이 될 경우 Block 해제
        /// </summary>
        public void EnableAbilityTag(GameplayTagContainer container)
        {
            if (container == null)
            {
                return;
            }
            
            foreach (GameplayTag gameplayTag in container.Tags)
            {
                EnableAbilityTag(gameplayTag);
            }
        }

        /// <summary>
        /// ASC에 태그 부여 및 스택 증가
        /// </summary>
        public void GrantTag(GameplayTag gameplayTag)
        {
            _grantedTagStacks.AddTag(gameplayTag);
        }
        
        /// <summary>
        /// ASC에 태그 부여 및 스택 증가
        /// </summary>
        public void GrantTag(GameplayTagContainer container)
        {
            if (container == null)
            {
                return;
            }
            
            foreach (GameplayTag gameplayTag in container.Tags)
            {
                GrantTag(gameplayTag);
            }
        }
        
        /// <summary>
        /// Granted 태그 스택 감소
        /// </summary>
        public void RemoveGrantedTag(GameplayTag gameplayTag)
        {
            _grantedTagStacks.RemoveTag(gameplayTag);
        }

        /// <summary>
        /// Granted 태그 스택 감소
        /// </summary>
        public void RemoveGrantedTag(GameplayTagContainer container)
        {
            if (container == null)
            {
                return;
            }
            
            foreach (GameplayTag gameplayTag in container.Tags)
            {
                RemoveGrantedTag(gameplayTag);
            }
        }
        
        #endregion
        /* Effects */
        #region Effects 
        /// <summary>
        /// ASC의 OwnerCharacter에게 이펙트를 적용한다.
        /// </summary>
        public EffectHandle ApplyEffect(EffectData effect, MonoBehaviour source = null)
        {
            EffectExecutionInfo executionInfo = new EffectExecutionInfo(effect);
            
            if (effect == null)
            {
                return new EffectHandle(-1);
            }
            
            if (effect.DurationPolicy == EEffectDurationPolicy.Instant)
            {
                ExecuteInstantEffect(effect);
                return new EffectHandle(-1);
            }
            
            
            EffectHandle handle = new EffectHandle(++_effectCounter);
            _appliedEffects.Add(handle,executionInfo);
            
            foreach (GameplayTag tagToGrant in effect.TagsToGrant.Tags)
            {
                GrantTag(tagToGrant);
            }
            
            UpdateEffects();
            return handle;
        }
        
        /// <summary>
        /// EffectHandle을 통해 적용된 이펙트 목록에서 이펙트를 제거한다. 
        /// </summary>
        public void RemoveEffect(EffectHandle handle)
        {
            if (_appliedEffects.TryGetValue(handle, out EffectExecutionInfo effect))
            {
                foreach (GameplayTag tagToRelease in effect.Data.TagsToGrant.Tags)
                {
                    RemoveGrantedTag(tagToRelease);
                }
            }
            _appliedEffects.Remove(handle);
        }

        /// <summary>
        /// 이펙트 적용(갱신)시 호출할 콜백을 등록
        /// </summary>
        public void BindCallbackForEffectExecution(EffectHandle handle, EffectExecutionInfo.OnEffectExecuteSignature callback)
        {
            if (_appliedEffects.TryGetValue(handle, out EffectExecutionInfo executionInfo))
            {
                executionInfo.OnEffectExecute += callback;
            }
        }
        
        // 이펙트 적용 주기에 따라 이펙트 갱신 코루틴을 실행하거나 중지
        private void UpdateEffectCoroutine()
        {
            if (_hasPeriodic && _effectCoroutine == null)
            {
                _effectCoroutine = StartCoroutine(CoUpdateEffects());
            }
            else if (!_hasPeriodic && _effectCoroutine != null)
            {
                StopCoroutine(_effectCoroutine);
                _effectCoroutine = null;
            }
        }
        
        // 이펙트 갱신 코루틴
        private IEnumerator CoUpdateEffects()
        {
            while (_hasPeriodic)
            {
                yield return new WaitForSeconds(_minInterval);
                UpdateEffects();
            }
        }
        
        // 등록되어 있는 이펙트 효과를 적용하고 적용 시간 갱신
        private void UpdateEffects()
        {
            AttributeSet.InitAttributeCurrentValue();
            ProcessEffects();
            AttributeSet.UpdateAttributeValue();
        }
        
        // 이펙트를 적용하고 적용시간을 갱신
        private void ProcessEffects()
        {
            _effectsToRemove.Clear();
            _minInterval = float.MaxValue;
            _hasPeriodic = false;
            
            foreach ((EffectHandle handle, EffectExecutionInfo executionInfo) in _appliedEffects)
            {
                executionInfo.UpdateExecutionTime();
                
                // HasDuration 타입일 때 지속시간이 지났으면 이펙트를 제거목록에 추가
                if (executionInfo.DurationPolicy == EEffectDurationPolicy.HasDuration)
                {
                    if (executionInfo.FirstExecutionTime + executionInfo.Duration <= Time.time)
                    {
                        _effectsToRemove.Add(handle);
                        continue;
                    }
                }

                if (!executionInfo.IsPeriodic)
                {
                    continue;
                }
                
                // Periodic일 경우 _minInterval을 갱신
                _hasPeriodic = true;
                
                if (executionInfo.Period < _minInterval )
                {
                    _minInterval = executionInfo.Period;
                }
            }

            // 종료된 이펙트 제거
            foreach (EffectHandle handle in _effectsToRemove)
            {
                RemoveEffect(handle);
            }
            
            // 남아있는 이펙트 적용
            foreach ((EffectHandle handle, EffectExecutionInfo executionInfo) in _appliedEffects)
            {
                ExecuteEffect(executionInfo,handle);
            }
        }
        
        // Instant타입 이펙트의 효과를 적용
        private void ExecuteInstantEffect(EffectData effectData)
        {
            ApplyModifier(effectData.Modifiers,true,true);
            AttributeSet.UpdateAttributeValue();
        }
        
        // HasDuration과 Infinite타입 이펙트를 적용시킴
        private void ExecuteEffect(EffectExecutionInfo executionInfo,EffectHandle handle)
        {
            bool toBase = executionInfo.IsPeriodic;
            bool toCurrent = !executionInfo.IsPeriodic;
            
            // 덧셈, 곱셈, 덮어쓰기 순으로 적용
            ApplyModifier(executionInfo.AddModifiers, toBase, toCurrent);
            ApplyModifier(executionInfo.MultiplyModifiers, toBase, toCurrent);
            ApplyModifier(executionInfo.OverrideModifiers,toBase,toCurrent);
            
            executionInfo.OnExecute();
        }
        
        private void ApplyModifier(List<EffectModifier>  modifiers,bool toBase, bool toCurrent)
        {
            foreach (var modifier in modifiers)
            {
                Attribute attribute = AttributeSet.GetAttribute(modifier.AttributeDef);
                float magnitude = modifier.GetMagnitude(AttributeSet);

                Func<float, float, float> operation = modifier.ModifierOp switch
                {
                    EModifierOp.Add => (current, target) => current + target,
                    EModifierOp.Multiply => (current, target) => current * target,
                    EModifierOp.Override => (_, target) => target,
                    _ => null
                };
                
                if (toBase)
                {
                    attribute.BaseValue = operation(attribute.BaseValue, magnitude);
                }
                if (toCurrent)
                {
                    attribute.CurrentValue = operation(attribute.CurrentValue, magnitude);
                }
            }
        }
        
        #endregion
        
        // 이벤트 유틸
        public UnregisterEventHandle WaitAbilityEvent(EAbilityEventType eventType,GameplayTag abilityTag,Action callback)
        {
            return GameplayEventManager.WaitGameplayEvent(gameObject, new GameplayTag(eventType.ToString()), (evt) =>
            {
                AbilityBase ability = evt.Instigator as AbilityBase;
                if (ability == null)
                {
                    return;
                }
                if (ability.AbilityTags.HasTagExact(abilityTag))
                {
                    callback?.Invoke();
                }
            });
        }
        /// <summary>
        /// Tag에 해당하는 어빌리티를 활성화하고 InputPerformed의 CallbackContext를 전달
        /// </summary>
        /// <param name="abilityTag">어빌리티 태그</param>
        /// <param name="context">InputCallbackContext</param>
        public void AbilityInputTagPressed(GameplayTag abilityTag, InputAction.CallbackContext context)
        {
            foreach ((AbilitySpecHandle specHandle, AbilityActivationInfo activationInfo) in _activationInfos)
            {
                if (activationInfo.AbilityTags.HasTagExact(abilityTag))
                {
                    TryActivateAbility(specHandle);
                    AbilityInputPerformed(specHandle,context);
                }
            }
        }
        
        /// <summary>
        /// Tag에 해당하는 어빌리티를 활성화하고 InputCanceled CallbackContext를 전달
        /// </summary>
        /// <param name="abilityTag">어빌리티 태그</param>
        /// <param name="context">InputCallbackContext</param>
        public void AbilityInputTagReleased(GameplayTag abilityTag, InputAction.CallbackContext context)
        {
            foreach ((AbilitySpecHandle specHandle, AbilityActivationInfo activationInfo) in _activationInfos)
            {
                if (activationInfo.AbilityTags.HasTagExact(abilityTag))
                {
                    AbilityInputCanceled(specHandle,context);
                }
            }
        }
    }
}