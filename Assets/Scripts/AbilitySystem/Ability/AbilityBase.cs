/*
 * Class: AbilityBase
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: 모든 어빌리티의 Base 클래스
 */

using System;
using Character;
using CustomEvents;
using UnityEngine;
using UnityEngine.InputSystem;
using Utils;
using Utils.GameplayTags;
using CustomEvent = CustomEvents.CustomEvent;

namespace AbilitySystem.Ability
{
    public class AbilityBase : SceneObject
    {
        // 어빌리티 인스턴스 Id
        private static long s_idGenerator;
        public long InstanceId { get; private set; }
        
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

        private AbilitySystemComponent _ownerASC;
        /// <summary>
        /// 어빌리티를 소유하는 ASC
        /// </summary>
        public AbilitySystemComponent OwnerASC
        {
            get { return _ownerASC; }
        }

        private CharacterBase _ownerCharacter;
        /// <summary>
        /// 어빌리티를 소유하는 캐릭터
        /// </summary>
        public CharacterBase OwnerCharacter
        {
            get { return _ownerCharacter; }
        }

        private AbilitySpec _abilitySpec;
        /// <summary>
        /// 현재 어빌리티 스펙
        /// </summary>
        public AbilitySpec Spec
        {
            get { return _abilitySpec; }
        }

        private bool _isActived;
        
        // 쿨타임 설정값
        [Tooltip("쿨타임 설정값")]
        public float CoolDownDuration;
        
        // Activate시 true가 되며, EndAbility에서 false가 된다.
        public bool IsActived
        {
            get { return _isActived; }
        }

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
        public delegate void OnInputActionSignature(InputAction.CallbackContext obj);
        public OnInputActionSignature OnAbilityInputPerformed = null;
        public OnInputActionSignature OnAbilityInputCanceled = null;
        
        // 어빌리티 활성 정보
        protected AbilityActivationInfo ActivationInfo;

        protected override bool Initialize()
        {
            base.Initialize();
            InstanceId = ++s_idGenerator;
            AbilityTags.Init();
            return true;
        }

        private bool _isInitialized;

        // ASC와 캐릭터 정보를 저장
        public virtual void Init(AbilitySystemComponent ownerASC, AbilitySpec spec)
        {
            _ownerASC = ownerASC;
            _ownerCharacter = _ownerASC.OwnerCharacter;
            _abilitySpec = spec;
            _isInitialized = true;
        }

        /// <summary>
        /// AbilitySystemComponent에 어빌리티가 부여된 후 호출되어 Init함수 실행
        /// </summary>
        /// <param name="ownerASC">어빌리티를 소유한 ASC</param>
        /// <param name="spec">부여된 어빌리티 Spec</param>
        /// <param name="activationInfo">활성 정보</param>
        public virtual void OnGrantedAbility(AbilitySystemComponent ownerASC, AbilitySpec spec, AbilityActivationInfo activationInfo)
        {
            if (!_isInitialized)
            {
                Init(ownerASC, spec);
            }

            ActivationInfo = activationInfo;
            
            // Passive 어빌리티인 경우 부여 즉시 활성화
            if (AbilityType == EAbilityActivationType.Passive)
            {
                ownerASC.TryActivateAbility(Spec);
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

            foreach (EGameplayTag blockTag in RestrictAbilityTags.Tags)
            {
                if (OwnerASC.HasTag(blockTag))
                {
                    return false;
                }
            }

            // 이미 활성화중이고 종료되지 않은 어빌리티인 경우 다시 활성화하지 않고 무시
            if (_isActived)
            {
                return true;
            }

            _isActived = true;
            
            if (CancelAbilityTags.Tags.Count > 0)
            {
                OwnerASC.CancelAbilityByTag(CancelAbilityTags,OwnerCharacter);    
            }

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
                AbilityEvent activationEvent = ScriptableObject.CreateInstance<AbilityEvent>();
                activationEvent.EventType = EEventNames.OnActivateAbility;
                activationEvent.AbilityTags = AbilityTags;
                activationEvent.BlockAbilityTags = BlockAbilityTags;
                activationEvent.CancelAbilityTags = CancelAbilityTags;
                OwnerASC.NotifyEvent(activationEvent);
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
        protected void EndAbility()
        {
            if (_isActived)
            {
                OnEndAbility();
                Internal_EndAbility();    
            }
        }
        
        /// <summary>
        /// 어빌리티 종료시 동작의 구현
        /// </summary>
        protected virtual void OnEndAbility()
        {
            
        }

        // OnEndAbility 작업 후 호출되어, 정리작업을 수행
        private void Internal_EndAbility()
        {
            if (_isActived)
            {
                _isActived = false;

                if (OwnerASC == null)
                {
                    return;
                }

                // ~정리 작업
                
                // ASC에서 Wait이벤트로 등록된 콜백 제거
                UnregisterWaitEvents();
                
                if (ShouldGrantAbilityTags)
                {
                    OwnerASC.RemoveGrantedTag(AbilityTags);
                }
                
                OwnerASC.EnableAbilityTag(BlockAbilityTags);

                if (ShouldNotifyEnd)
                {
                    AbilityEvent activationEvent = ScriptableObject.CreateInstance<AbilityEvent>();
                    activationEvent.EventType = EEventNames.OnEndAbility;
                    activationEvent.AbilityTags = AbilityTags;
                    activationEvent.BlockAbilityTags = BlockAbilityTags;
                    activationEvent.CancelAbilityTags = CancelAbilityTags;
                    OwnerASC.NotifyEvent(activationEvent);
                }
                
                OwnerASC.RemoveActiveAbilityGameObject(this);
                
                if (InstancingPolicy == EAbilityInstancingPolicy.InstancePerActivation || !OwnerASC.HasAbility(Spec))
                {
                    Destroy(gameObject);
                }
            }
        }

        /// <summary>
        /// 어빌리티 실행을 취소시키고 유발자를 전달 받음
        /// </summary>
        /// <param name="instigator">취소 유발자</param>
        public void CancelAbility(SceneObject instigator)
        {
            OnCanceledAbility(instigator);
            if (ShouldNotifyEnd)
            {
                AbilityEvent activationEvent = ScriptableObject.CreateInstance<AbilityEvent>();
                activationEvent.EventType = EEventNames.OnCancelAbility;
                activationEvent.AbilityTags = AbilityTags;
                activationEvent.BlockAbilityTags = BlockAbilityTags;
                activationEvent.CancelAbilityTags = CancelAbilityTags;
                OwnerASC.NotifyEvent(activationEvent);
            }
            EndAbility();
        }
        
        /// <summary>
        ///  // 어빌리티 실행 취소 동작의 구현
        /// </summary>
        /// <param name="instigator">취소 유발자</param>
        protected virtual void OnCanceledAbility(SceneObject instigator)
        {
            
        }

        // UpdateAbility를 호출하며, 어빌리티는 UpdateAbility를 상속받아 사용
        private void Update()
        {
            if (_isActived)
            {
                // Passive 어빌리티일 경우 Block되었으면 Update를 실행하지 않음
                if (AbilityType == EAbilityActivationType.Passive && !OwnerASC.IsActivatable(Spec))
                {
                    return;
                }
                
                UpdateAbility();
            }
        }

        /// <summary>
        /// 어빌리티의 Update 함수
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

        protected override void OnDisable()
        {
            base.OnDisable();
            EndAbility();
        }

        private Action _unregisterOps;
        
        /// <summary>
        /// ASC에 이벤트를 등록하고 해당 이벤트를 ASC가 전달받으면 콜백함수 실행
        /// </summary>
        /// <param name="eventName">발생을 기다리는 이벤트 이름</param>
        /// <param name="callback">이벤트 발생후 실행할 콜백</param>
        protected void WaitEvent(string eventName, Action<CustomEvent> callback)
        {
            if (OwnerASC != null)
            {
                _unregisterOps += OwnerASC.RegisterWaitEvent(eventName, callback);
            }
        }

        /// <summary>
        /// ASC에 이벤트를 등록하고 해당 이벤트를 ASC가 전달받으면 콜백함수 실행, 어빌리티 종료시 등록된 콜백은 자동으로 제거된다.
        /// </summary>
        /// <param name="eventName">발생을 기다리는 이벤트 이름</param>
        /// <param name="callback">이벤트 발생후 실행할 콜백</param>
        protected void WaitEvent(EEventNames eventName, Action<CustomEvent> callback)
        {
            if (OwnerASC != null)
            {
                _unregisterOps += OwnerASC.RegisterWaitEvent(eventName, callback);
            }
        }

        // 이벤트에 대해 등록한 콜백을 제거
        protected void UnregisterWaitEvents()
        {
            if (_unregisterOps != null)
            {
                _unregisterOps.Invoke();
                _unregisterOps = null;
            }
        }

        /// <summary>
        /// 애니메이션 재생시간이 지나면 어빌리티 종료
        /// </summary>
        /// <param name="animationName"></param>
        protected Coroutine EndAbilityOnAnimationEnded(string animationName)
        {
            if (OwnerCharacter != null)
            {
                return this.WaitSeconds(OwnerCharacter.GetAnimationLength(animationName), EndAbility);
            }

            return null;
        }
    }
}
