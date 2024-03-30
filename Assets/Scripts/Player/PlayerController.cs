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
        private bool _isMoving = false;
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
            if (_character.CanMove && _isMoving)
            {
                _character.CharacterState = ECharacterState.Walk;
            }
            if (_character.ForwardDirection * _moveDirection < 0)
            {
                _character.ForwardDirection = _moveDirection;
            }
            
            _character.UpdateMove(_moveDirection);
        }
        void OnMove(InputAction.CallbackContext value)
        {
            _isMoving = true;
            
            float direction = value.ReadValue<float>();
            _moveDirection = value.ReadValue<float>();

            if (_character.CanMove)
            {
                _character.CharacterState = ECharacterState.Walk;
                Debug.Log(_character.CharacterState.ToString());
            }
        }

        void StopMove(InputAction.CallbackContext value)
        {
            _isMoving = false;
            _moveDirection = 0f;
            if (_character.CharacterState == ECharacterState.Walk)
            {
                _character.CharacterState = ECharacterState.Idle;
            }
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
            
            // DoAttack();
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
