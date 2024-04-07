/*
 * Class: AbilityBase
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: 모든 어빌리티의 Base 클래스
 */

using System;
using System.Collections;
using Character;
using UnityEngine;
using UnityEngine.InputSystem;
using Utils;
using Utils.GameplayTags;

namespace AbilitySystem.Ability
{
    public class AbilityBase : SceneObject
    {
        private static int s_idGenerator = 0;
        public int InstanceId { get; private set; }
        public string AbilityName = String.Empty;

        public Sprite Icon;

        public bool ShouldGrantAbilityTags = true;

        private AbilitySystemComponent _ownerASC;

        public AbilitySystemComponent OwnerASC
        {
            get { return _ownerASC; }
        }

        private CharacterBase _ownerCharacter;

        public CharacterBase OwnerCharacter
        {
            get { return _ownerCharacter; }
        }

        private AbilitySpec _abilitySpec;

        public AbilitySpec Spec
        {
            get { return _abilitySpec; }
        }

        private bool _isActived = false;

        public bool IsActived
        {
            get { return _isActived; }
        }

        public GameplayTagContainer AbilityTags = new GameplayTagContainer();
        public GameplayTagContainer BlockAbilityTags = new GameplayTagContainer();
        public GameplayTagContainer CancelAbilityTags = new GameplayTagContainer();

        public EAbilityInstancingPolicy InstancingPolicy = EAbilityInstancingPolicy.InstancePerActivation;

        public delegate void OnInputActionSignature(InputAction.CallbackContext obj);

        public OnInputActionSignature OnAbilityInputPerformed = null;
        public OnInputActionSignature OnAbilityInputCanceled = null;
        
        
        protected virtual void Awake()
        {
            InstanceId = ++s_idGenerator;
            AbilityTags.Init();
        }

        private bool _isInitialized = false;

        // ASC와 캐릭터 정보를 저장
        public void Init(AbilitySystemComponent ownerASC, AbilitySpec spec)
        {
            _ownerASC = ownerASC;
            _ownerCharacter = _ownerASC.OwnerCharacter;
            _abilitySpec = spec;
            _isInitialized = true;
        }

        // AbilitySystemComponent에 어빌리티가 부여된 후 호출되어 Init함수 실행
        public virtual void OnGrantedAbility(AbilitySystemComponent ownerASC, AbilitySpec spec)
        {
            if (!_isInitialized)
            {
                Init(ownerASC, spec);
            }
        }

        public void ActivateAbility()
        {
            if (OwnerASC == null)
            {
                return;
            }

            // 이미 활성화중이고 종료되지 않은 어빌리티인 경우 다시 활성화하지 않고 무시
            if (_isActived)
            {
                return;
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
            
            OnActivateAbility();
        }

        // 어빌리티의 실행 동작의 구현
        protected virtual void OnActivateAbility()
        {

        }

        // 어빌리티를 종료, 명시적으로 호출되어야 함
        public void EndAbility()
        {
            if (_isActived)
            {
                OnEndAbility();
                Internal_EndAbility();    
            }
        }

        // 어빌리티 종료 동작의 구현
        protected virtual void OnEndAbility()
        {

        }

        // OnEndAbility 작업 후 호출되어, 어빌리티 오브젝트를 삭제 
        private void Internal_EndAbility()
        {
            if (_isActived)
            {
                _isActived = false;

                if (OwnerASC == null)
                {
                    return;
                }

                // 정리 작업
                OwnerASC.RemoveActivedAbilityGameObject(this);
                UnregisterWaitEvents();
                
                if (ShouldGrantAbilityTags)
                {
                    OwnerASC.RemoveGrantedTag(AbilityTags);
                }
                
                OwnerASC.EnableAbilityTag(BlockAbilityTags);
                
                // 실행 당 인스턴스인 경우 어빌리티가 종료되면 어빌리티 오브젝트 삭제
                if (InstancingPolicy == EAbilityInstancingPolicy.InstancePerActivation || OwnerASC == null)
                {
                    GameplayLibrary.Destroy(gameObject);
                }
            }
        }

        // 어빌리티 실행을 취소시키고 유발자를 전달 받음
        public void CancelAbility(SceneObject instigator)
        {
            OnCanceledAbility(instigator);
            EndAbility();
        }

        // 어빌리티 실행 취소 동작의 구현
        protected virtual void OnCanceledAbility(SceneObject instigator)
        {
            
        }

        // UpdateAbility를 호출하며, 어빌리티는 UpdateAbility를 상속받아 사용
        private void Update()
        {
            if (_isActived)
            {
                UpdateAbility();
            }
        }

        // 어빌리티의 Update 함수
        protected virtual void UpdateAbility()
        {
            
        }

        // Id를 기반으로 GetHashCode 오버라이드
        public override int GetHashCode()
        {
            return InstanceId;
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

        private void OnDisable()
        {
            EndAbility();
        }

        private AbilitySystemComponent.UnregisterOp _unregisterOps = null;

        protected void WaitEvent(string eventName, Action<CustomEvent> callback)
        {
            if (OwnerASC != null)
            {
                _unregisterOps += OwnerASC.RegisterWaitEvent(eventName, callback);
            }
        }

        protected void UnregisterWaitEvents()
        {
            if (_unregisterOps != null)
            {
                _unregisterOps.Invoke();
                _unregisterOps = null;
            }
        }

        protected void EndAbilityOnAnimationEnded(string animationName)
        {
            if (OwnerCharacter != null)
            {
                this.WaitSeconds(OwnerCharacter.GetAnimationLength(animationName), () => { EndAbility(); });
            }
        }
    }
}
