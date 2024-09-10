/*
 * Class: AbilityBase
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: 모든 어빌리티의 Base 클래스
 */

using Character;
using Character.Player;
using System;
using System.Collections.Generic;
using GameplayTagSystem;
using GameplayTagSystem.Event;
using Scene;
using UnityEngine;
using UnityEngine.InputSystem;
using Utils;

namespace AbilitySystem
{
    public class AbilityBase : MonoBehaviour
    {
        // 어빌리티 인스턴스 Id
        public long InstanceId { get; private set; }
        
        private static long s_idGenerator;
        private bool _isInitialized;
        
        [Tooltip("어빌리티 이름")]
        public string AbilityName = String.Empty;
        [Tooltip("어빌리티 설명 텍스트")]
        public string AbilityDescription = String.Empty;
        
        // 어빌리티 타입 (Passive 또는 Active)
        [Tooltip("어빌리티 타입 (Passive 또는 Active)")]
        public EAbilityActivationType AbilityType = EAbilityActivationType.Active;
        
        // 어빌리티 Icon 이미지
        [Tooltip("어빌리티 Icon 이미지")]
        public Sprite Icon;

        // true일 경우 활성화시 ASC에 어빌리티 태그를 부여
        [Tooltip("true일 경우 활성화시 ASC에 어빌리티 태그를 부여")]
        public bool ShouldGrantAbilityTags = true;
        
        // 어빌리티를 소유하는 ASC
        public AbilitySystemComponent OwnerASC { get; private set; }

        private IAbilitySystemInterface _owner;

        // 캐릭터
        private CharacterBase _ownerCharacter;

        protected CharacterBase OwnerCharacter
        {
            get
            {
                if (_ownerCharacter == null)
                {
                    _ownerCharacter = _owner as CharacterBase; 
                }

                return _ownerCharacter;
            }
        }
        
        
        /// 현재 어빌리티 스펙
        public AbilitySpec Spec { get; private set; }

        public AbilitySpecHandle SpecHandle => ActivationInfo.SpecHandle;

        // 쿨타임 설정값
        [Tooltip("쿨타임 설정값")]
        public float CoolDownDuration;
        
        // Activate시 true가 되며, EndAbility에서 false가 된다.
        public bool IsActived { get; private set; }

        // 이 어빌리티를 나타내는 태그
        [Tooltip("이 어빌리티를 나타내는 태그")]
        public GameplayTagContainer AbilityTags = new GameplayTagContainer();
        // 다른 어빌리티의 AbilityTags에 BlockAbilityTags의 Tag가 포함된 경우 해당 어빌리티를 활성을 차단함
        [Tooltip("다른 어빌리티의 AbilityTags에 BlockAbilityTags의 Tag가 포함된 경우 해당 어빌리티를 활성을 차단함")]
        public GameplayTagContainer BlockAbilityTags = new GameplayTagContainer();
        // 이미 활성중인 다른 어빌리티의 AbilityTags에 CancelAbilityTags의 Tag가 포함된 경우 해당 어빌리티를 캔슬함
        [Tooltip("이미 활성중인 다른 어빌리티의 AbilityTags에 CancelAbilityTags의 Tag가 포함된 경우 해당 어빌리티를 캔슬함")]
        public GameplayTagContainer CancelAbilityTags = new GameplayTagContainer();
        [Tooltip("이 어빌리티의 활성화를 차단하는")]
        public GameplayTagContainer RestrictAbilityTags = new GameplayTagContainer();
        
        // 인스턴스 생성 방식, InstancePerActivation은 어빌리티를 실행할 때마다 해당 어빌리티 객체를 생성함.
        [Tooltip("인스턴스 생성 방식, InstancePerActivation은 어빌리티를 실행할 때마다 해당 어빌리티 객체를 생성함.")]
        public EAbilityInstancingPolicy InstancingPolicy = EAbilityInstancingPolicy.InstancePerCharacter;

        // 어빌리티의 활성을 알리는 이벤트 발생 여부
        [Tooltip("어빌리티의 활성을 알리는 이벤트 발생 여부")]
        public bool ShouldNotifyActivation = true;
        // 어빌리티의 종료를 알리는 이벤트 발생 여부
        [Tooltip("어빌리티의 종료를 알리는 이벤트 발생 여부")]
        public bool ShouldNotifyEnd = true;
        
        // 인풋이벤트와 결합을 위한 델리게이트
        public InputAction AbilityInputAction { get; private set; }
        public Action<InputAction.CallbackContext> OnAbilityInputPerformed = null;
        public Action<InputAction.CallbackContext> OnAbilityInputCanceled = null;
        
        // 어빌리티 활성 정보
        public AbilityActivationInfo ActivationInfo { get; private set; }
        
        private readonly List<UnregisterEventHandle> _waitEventHandles = new List<UnregisterEventHandle>();
        
        protected virtual void Awake()
        {
            InstanceId = ++s_idGenerator;
        }
        
        // ASC와 Owner 정보를 저장
        public virtual void Init(AbilityActivationInfo activationInfo)
        {
            ActivationInfo = activationInfo;
            OwnerASC = ActivationInfo.Owner;
            Spec = OwnerASC.GetSpecFromHandle(ActivationInfo.SpecHandle);
            _owner = OwnerASC.Owner;
            _isInitialized = true;
            SetInputAction(activationInfo.AbilityInputAction);
        }

        public void SetInputAction(InputAction inputAction)
        {
            if (AbilityInputAction != null)
            {
                AbilityInputAction.performed -= InvokeAbilityInputPerformed;
                AbilityInputAction.canceled -= InvokeAbilityInputCanceled;
            }
            
            AbilityInputAction = inputAction;
            
            if (AbilityInputAction == null) return;
            
            AbilityInputAction.performed -= InvokeAbilityInputPerformed;
            AbilityInputAction.performed += InvokeAbilityInputPerformed;
            AbilityInputAction.canceled -= InvokeAbilityInputCanceled;
            AbilityInputAction.canceled += InvokeAbilityInputCanceled;
        }

        private void InvokeAbilityInputPerformed(InputAction.CallbackContext context)
        {
            OnAbilityInputPerformed?.Invoke(context);
        }
        private void InvokeAbilityInputCanceled(InputAction.CallbackContext context)
        {
            OnAbilityInputCanceled?.Invoke(context);
        }

        /// <summary>
        /// AbilitySystemComponent에 어빌리티가 부여된 후 호출되어 Init함수 실행
        /// </summary>
        public virtual void OnGrantedAbility(AbilityActivationInfo activationInfo)
        {
            if (!_isInitialized)
            {
                Init(activationInfo);
            }
            
            // Passive 어빌리티인 경우 부여 즉시 활성화
            if (AbilityType == EAbilityActivationType.Passive)
            {
                OwnerASC.TryActivateAbility(activationInfo.SpecHandle);
            }
        }

        /// <summary>
        /// 어빌리티 활성화
        /// </summary>
        public bool ActivateAbility()
        {
            if (OwnerASC == null)
            {
                return false;
            }

            // Owner가 제한 태그를 가지고 있으면 활성화하지 않음
            foreach (GameplayTag blockTag in RestrictAbilityTags.Tags)
            {
                if (OwnerASC.HasTag(blockTag))
                {
                    return false;
                }
            }

            // 이미 활성화중이고 종료되지 않은 어빌리티인 경우 다시 활성화하지 않고 무시
            if (IsActived)
            {
                return true;
            }
            IsActived = true;
            
            // CancelAbilityTags에 해당하는 어빌리티들을 취소
            if (CancelAbilityTags.Tags.Count > 0)
            {
                OwnerASC.CancelAbilityByTag(CancelAbilityTags,OwnerASC);    
            }
            
            // BlockAbilityTags에 해당하는 어빌리티들을 이 어빌리티 활성화동안 Block
            if (BlockAbilityTags.Tags.Count > 0)
            {
                OwnerASC.BlockAbilityTag(BlockAbilityTags);    
            }
            
            if (ShouldGrantAbilityTags)
            {
                OwnerASC.GrantTag(AbilityTags);
            }
            
            if (ShouldNotifyActivation)
            {
                SendAbilityEvent(EAbilityEventType.OnActivate);    
            }
            
            OnActivateAbility();
            
            return true;
        }

        /// <summary>
        /// 어빌리티의 실행 동작의 구현
        /// </summary>
        protected virtual void OnActivateAbility()
        {
        }

        /// <summary>
        /// 어빌리티를 종료, 명시적으로 호출되어야 함
        /// </summary>
        protected void EndAbility(bool canceled = false)
        {
            if (IsActived)
            {
                OnEndAbility();
                FinalizeAbility(canceled);
            }
        }
        
        /// <summary>
        /// 어빌리티 종료시 동작의 구현
        /// </summary>
        protected virtual void OnEndAbility()
        {
           
        }

        // OnEndAbility 작업 후 호출되어, 정리작업을 수행
        private void FinalizeAbility(bool canceled = false)
        {
            if (!IsActived)
            {
                return;
            }
            
            IsActived = false;

            if (OwnerASC == null)
            {
                return;
            }
            
            // ASC에서 Wait이벤트로 등록된 콜백 제거
            UnregisterWaitEvents();
            
            if (ShouldGrantAbilityTags)
            {
                OwnerASC.RemoveGrantedTag(AbilityTags);
            }
            
            if (BlockAbilityTags.Tags.Count > 0)
            {
                OwnerASC.EnableAbilityTag(BlockAbilityTags);
            }
            
            OwnerASC.RemoveFromActivatedAbilities(this);
            
            if (ShouldNotifyEnd)
            {
                EAbilityEventType eventType = canceled ? EAbilityEventType.OnCancel : EAbilityEventType.OnEnd;
                SendAbilityEvent(eventType);
            }
            
            if (InstancingPolicy == EAbilityInstancingPolicy.InstancePerActivation || !OwnerASC.HasAbility(ActivationInfo.SpecHandle))
            {
                Destroy(gameObject);
            }
        }
        
        /// <summary>
        /// 어빌리티 실행을 취소시키고 유발자를 전달 받음
        /// </summary>
        public void CancelAbility(MonoBehaviour instigator)
        {
            OnCanceledAbility(instigator);
            EndAbility();
        }
        
        /// <summary>
        /// 어빌리티 실행 취소 동작의 구현
        /// </summary>
        protected virtual void OnCanceledAbility(MonoBehaviour instigator)
        {
        }

        // UpdateAbility를 호출하며, 어빌리티는 UpdateAbility를 상속받아 사용
        private void Update()
        {
            if (!IsActived)
            {
                return;
            }
            // Passive 어빌리티일 경우 Block되었으면 Update를 실행하지 않음
            if (AbilityType == EAbilityActivationType.Passive && OwnerASC.IsAbilityBlocked(ActivationInfo.SpecHandle))
            {
                return;
            }
            
            UpdateAbility();
        }

        /// <summary>
        /// 어빌리티의 Update 함수 구현
        /// </summary>
        protected virtual void UpdateAbility()
        {
        }

        // Id를 기반으로 GetHashCode 오버라이드
        public override int GetHashCode()
        {
            return InstanceId.GetHashCode();
        }

        // Id를 기반으로 Equals 오버라이드
        public override bool Equals(object obj)
        {
            if (obj is AbilityBase other)
            {
                return this.InstanceId == other.InstanceId;
            }
            return false;
        }

        protected virtual void OnEnable()
        {
            if (ActivationInfo != null)
            {
                SetInputAction(ActivationInfo.AbilityInputAction);
            }
        }

        protected virtual void OnDisable()
        {
            EndAbility();
            SetInputAction(null);
        }
        
        /// <summary>
        /// 이벤트를 등록하고 해당 이벤트를 전달받으면 콜백함수 실행.
        /// </summary>
        protected void WaitEvent(GameplayTag eventTag, Action<GameplayEvent> callback)
        {
            if (OwnerASC != null)
            {
                _waitEventHandles.Add(GameplayEventManager.WaitGameplayEvent(OwnerASC.gameObject, eventTag,callback));
            }
        }
        //
        // protected void WaitEvent(string tagName,Action<GameplayEvent> callback)
        // {
        //     WaitEvent(new GameplayTag(tagName),callback);
        // }
        
        protected void WaitEvent(Enum enumType,Action<GameplayEvent> callback)
        {
            WaitEvent(new GameplayTag(enumType.ToString()),callback);
        }

        // 이벤트에 대해 등록한 콜백을 제거
        private void UnregisterWaitEvents()
        {
            foreach (var handle in _waitEventHandles)
            {
                handle.Invoke();
            }
            _waitEventHandles.Clear();
        }

        protected Coroutine ReserveEndWithAnimation(string animationName)
        {
            return this.WaitSeconds(OwnerCharacter.GetAnimationLength(animationName), ()=> EndAbility());
        }
        
        private void SendAbilityEvent(EAbilityEventType eventType)
        {
            GameplayEvent gameplayEvent = new GameplayEvent();
            gameplayEvent.EventTag = new GameplayTag(eventType.ToString());
            gameplayEvent.Instigator = this;
            if (OwnerCharacter is KnightCharacter)
            {
                TagTest test = Managers.UIManager.GetUI<TagTest>();
                test.TestText.text = AbilityName + eventType.ToString();
            }
            GameplayEventManager.SendGameplayEvent(OwnerASC.gameObject,gameplayEvent);
        }
    }
}
