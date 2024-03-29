using Character;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerController : MonoBehaviour
    {
        private DefaultInputs _input = null;
        private CharacterBase _character = null;
        private float _moveDirection = 0f;
        private void Awake()
        {
            _input = new DefaultInputs();
            _character = GetComponent<CharacterBase>();
        }
        private void OnEnable()
        {
            _input.Enable();
            _input.DefaultContext.Move.performed += OnMove;
            _input.DefaultContext.Move.canceled += StopMove;
            _character.CanMove = true;

            _input.DefaultContext.Attack.performed += OnAttack;

            _input.DefaultContext.Jump.performed += OnJump;
        }

        private void OnDisable()
        {
            _input.Disable();
            _input.DefaultContext.Move.performed -= OnMove;
            _character.CanMove = false;
        }
        private void FixedUpdate()
        {
            _character.UpdateMove(_moveDirection);
            _character.UpdateForwardDirection(_moveDirection);
        }
        void OnMove(InputAction.CallbackContext value)
        {
            float direction = value.ReadValue<float>();
            _moveDirection = value.ReadValue<float>();
        }

        void StopMove(InputAction.CallbackContext value)
        {
            _moveDirection = 0f;
        }

        void OnAttack(InputAction.CallbackContext value)
        {
            // 이미 공격중인 상태면 바로 종료
            if (_character.CharacterState == ECharacterState.Attack)
            {
                return;
            }
        
            _character.CanMove = false;
            _character.CharacterState = ECharacterState.Attack;
            _character.WaitAndReturnToState(_character.GetAnimationLength("Attack1"),ECharacterState.Idle);
        }

        void OnJump(InputAction.CallbackContext value)
        {
            if (_character.IsGrounded)
            {
                _character.Jump();
            }
        }
    }
}
