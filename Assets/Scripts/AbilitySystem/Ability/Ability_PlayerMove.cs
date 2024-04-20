/*
 * Class: Ability_PlayerMove
 * Author: Yuchan Bae
 * Created: 2024년 4월 5일 금요일
 * Description: 플레이어 이동 어빌리티
 */


using System;
using Character;
using Controller;
using Inputs;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AbilitySystem.Ability
{
    public class Ability_PlayerMove : AbilityBase
    {
        public float InputDelay = 0.05f;
        private float _lastPressedTime = 0.0f;
        private float _moveDirection = 0f;

        public override void Init(AbilitySystemComponent ownerASC, AbilitySpec spec)
        {
            base.Init(ownerASC, spec);
            InstancingPolicy = EAbilityInstancingPolicy.InstancePerCharacter;
            AbilityType = EAbilityActivationType.Passive;
        }

        private PlayerController _playerController;
        private DefaultInputs _playerInput;

        public override void OnGrantedAbility(AbilitySystemComponent ownerASC, AbilitySpec spec, AbilityActivationInfo activationInfo)
        {
            base.OnGrantedAbility(ownerASC, spec, activationInfo);
            OnAbilityInputPerformed += OnMove;
            OnAbilityInputCanceled += OnCancelMove;
        }

        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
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
            _lastPressedTime = Time.time;
            _moveDirection = value.ReadValue<float>();
        }

        void OnCancelMove(InputAction.CallbackContext value)
        {
            StopMove();
        }
        void StopMove()
        {
            _moveDirection = 0f;
            OwnerCharacter.UpdateMove(_moveDirection);
        }
        protected override void UpdateAbility()
        {
            base.UpdateAbility();

            if (Time.time < _lastPressedTime + InputDelay)
            {
                return;
            }
            
            if (OwnerCharacter.ForwardDirection * _moveDirection < 0)
            {
                OwnerCharacter.ForwardDirection = _moveDirection;
            }
        
            OwnerCharacter.UpdateMove(_moveDirection);
        }
        private void OnDestroy()
        {
            if (_playerController != null)
            {
                _playerInput.DefaultContext.Move.performed -= OnMove;
                _playerInput.DefaultContext.Move.canceled -= OnCancelMove;    
            }
        }
    }
}
