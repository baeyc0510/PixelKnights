/*
 * Class: Ability_PlayerMove
 * Author: Yuchan Bae
 * Created: 2024년 4월 5일 금요일
 * Description: 플레이어 이동 어빌리티
 */


using System;
using Character;
using Controller;
using UnityEngine.InputSystem;

namespace AbilitySystem.Ability
{
    public class Ability_PlayerMove : AbilityBase
    {
        private bool _isMoving = false;
        private float _moveDirection = 0f;
        
        protected override void Awake()
        {
            base.Awake();
            InstancingPolicy = EAbilityInstancingPolicy.InstancePerCharacter;
        }

        private PlayerController _playerController;
        private DefaultInputs _playerInput;
        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
            
            _playerController = OwnerCharacter.GetController<PlayerController>();
            _playerInput = _playerController.PlayerInput;
            
            _playerInput.DefaultContext.Move.performed += OnMove;
            _playerInput.DefaultContext.Move.canceled += StopMove;
        }

        protected override void OnEndAbility()
        {
            base.OnEndAbility();

            if (_playerController != null)
            {
                StopMove(new InputAction.CallbackContext());
                _playerInput.DefaultContext.Move.performed -= OnMove;
                _playerInput.DefaultContext.Move.canceled -= StopMove;    
            }
        }

        void OnMove(InputAction.CallbackContext value)
        {
            _isMoving = true;
            _moveDirection = value.ReadValue<float>();
        }

        void StopMove(InputAction.CallbackContext value)
        {
            _isMoving = false;
            _moveDirection = 0f;
            if ( OwnerCharacter.CharacterState == ECharacterState.Walk && !OwnerCharacter.IsJumping)
            {
                OwnerCharacter.CharacterState = ECharacterState.Idle;
            }
        }

        private void Update()
        {
            if (IsActived)
            {
                if (OwnerCharacter.CanMove && _isMoving && OwnerCharacter.IsGrounded)
                {
                    OwnerCharacter.CharacterState = ECharacterState.Walk;
                }
                if (OwnerCharacter.ForwardDirection * _moveDirection < 0)
                {
                    OwnerCharacter.ForwardDirection = _moveDirection;
                }
            
                OwnerCharacter.UpdateMove(_moveDirection);    
            }
        }
    }
}
