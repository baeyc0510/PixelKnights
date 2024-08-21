/*
 * Class: Ability_PlayerMove
 * Author: Yuchan Bae
 * Created: 2024년 4월 5일 금요일
 * Description: 플레이어 이동 어빌리티
 */

using CustomEvents;
using Sound;
using UnityEngine;
using UnityEngine.InputSystem;
using Utils;

namespace AbilitySystem.Ability
{
    public class Ability_PlayerMove : AbilityBase
    {
        // 입력 지연 시간
        public float InputDelay = 0.05f;
        // 마지막 입력 시간
        private float _lastPressedTime;
        // 캐릭터가 이동해야 하는 방향
        private float _moveDirection;
        private bool _isMovingStart = true;

        public override void Init(AbilitySystemComponent ownerASC, AbilitySpec spec)
        {
            base.Init(ownerASC, spec);
            InstancingPolicy = EAbilityInstancingPolicy.InstancePerCharacter;
            AbilityType = EAbilityActivationType.Passive;
        }


        public override void OnGrantedAbility(AbilitySystemComponent ownerASC, AbilitySpec spec, AbilityActivationInfo activationInfo)
        {
            base.OnGrantedAbility(ownerASC, spec, activationInfo);
            OnAbilityInputPerformed += OnMove;
            OnAbilityInputCanceled += OnCancelMove;
        }


        protected override void OnEndAbility()
        {
            base.OnEndAbility();
            StopMove();
        }

        protected override void OnCanceledAbility(SceneObject instigator)
        {
            base.OnCanceledAbility(instigator);
            StopMove();
        }

        void OnMove(InputAction.CallbackContext value)
        {

            if (_isMovingStart)
            { 
                _isMovingStart = false;
            }
            
            // 인풋 지연 시간을 적용
            if (Time.time < _lastPressedTime + InputDelay)
            {
                return;
            }
            _lastPressedTime = Time.time;
            _moveDirection = value.ReadValue<float>();
        }

        void OnCancelMove(InputAction.CallbackContext value)
        {
            EndAbility();
        }
        void StopMove()
        {
            _moveDirection = 0f;
            OwnerCharacter.UpdateMove(_moveDirection);
            _isMovingStart = true;
            
        }
        protected override void UpdateAbility()
        {
            base.UpdateAbility();

            // 캐릭터의 방향 조정
            if (OwnerCharacter.ForwardDirection * _moveDirection < 0)
            {
                OwnerCharacter.ForwardDirection = _moveDirection;
            }
            
            if (Mathf.Approximately(_moveDirection, 0.0f))
            {
                EndAbility();
            }
            
            var bounds = OwnerCharacter.CharacterCollider.bounds;
            Vector2 origin;
            
            if (_moveDirection < 0)
            {
                origin =  new Vector2(bounds.min.x, bounds.min.y);
            }
            else
            {
                origin = new Vector2(bounds.max.x, bounds.min.y);
            }
            
            RaycastHit2D hit = Physics2D.Raycast(origin, new Vector2(_moveDirection,0.0f), 0.1f, GameplayLibrary.GroundLayer);
            
            if (hit.collider != null)
            {
                OwnerCharacter.UpdateMove(0.0f);
            }
            else
            {
                // 캐릭터 이동
                OwnerCharacter.UpdateMove(_moveDirection);    
            }
            
            

            if (OwnerCharacter.IsGrounded)
            {
                Managers.SoundManager.UnmuteSound(ESoundName.KnightWalk,OwnerCharacter.gameObject);
            }
            else
            {
                Managers.SoundManager.MuteSound(ESoundName.KnightWalk,OwnerCharacter.gameObject);
            }
        }
    }
}
