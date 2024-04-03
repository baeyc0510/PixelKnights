/*
 * Class: PlayerController
 * Author: Yuchan Bae
 * Created: 2024년 3월 28일 금요일
 * Description: 플레이어 캐릭터의 조작을 담당하는 클래스
 */
using System;
using Character;
using Inventory;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerController : MonoBehaviour
    {
        private DefaultInputs _input = null;
        private PlayerBase _character = null;
        private float _moveDirection = 0f;
        private bool _isMoving = false;
                
        // UI
        public UI_InputConfig UIInputConfig = null;

        private void Awake()
        {
            _input = new DefaultInputs();
            _character = GetComponent<PlayerBase>();
        }
        private void OnEnable()
        {
            // Inputs
            _input.Enable();
            _input.DefaultContext.Move.performed += OnMove;
            _input.DefaultContext.Move.canceled += StopMove;
            _input.DefaultContext.Attack.performed += OnAttack;
            _input.DefaultContext.Jump.performed += OnJump;

            BindUIInputs();
        }
        private void BindUIInputs()
        {
            // Bind UI Inputs
            if (UIInputConfig != null)
            {
                foreach (var uiInputInfo in UIInputConfig.InputUIMap)
                {
                    InputAction action = _input.FindAction(uiInputInfo.ActionName);
                    if (action != null && uiInputInfo.UIPrefab != null)
                    {
                        string uiName = uiInputInfo.UIPrefab.name;
                        
                        action.performed += (context) =>
                        {
                            if(!Managers.UIManager.IsInScene(uiName))
                            {
                                Managers.UIManager.ShowUI(uiInputInfo.UIPrefab);
                            }
                            else
                            {
                                Managers.UIManager.CloseUI(uiName);
                            }
                        };
                    }
                }
            }
        }
        private void OnDisable()
        {
            _input.Disable();
            //_input.DefaultContext.Move.performed -= OnMove;
            _character.CanMove = false;
        }
        
        private void Update()
        {
            if (_character.CanMove && _isMoving && _character.IsGrounded)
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
            _moveDirection = value.ReadValue<float>();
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
            _character.PlayAttack();
        }

        void OnJump(InputAction.CallbackContext value)
        {
            _character.Jump();
        }
        
        // Temp
        private void Start()
        {
            GameObject hud = GameObject.Find("HUD");
            
            // 체력 UI 바인딩
            Transform healthBarTransform = hud.transform.Find("Vital/HealthBar");
            UI_SlideBar healthBar = healthBarTransform.GetComponent<UI_SlideBar>();

            _character.OnHealthChanged += (value) =>
            {
                healthBar.currentValue = value;
            };

            healthBar.currentValue = _character.CurrentHealth;
            healthBar.maxValue = _character.MaxHealth;

            // 골드 UI 바인딩
            Transform goldTransform = hud.transform.Find("Gold");
            TMP_Text goldText = goldTransform.GetComponent<TMP_Text>();
            
            InventoryComponent inventory = _character.GetInventory();
            
            goldText.SetText("GOLD : "+ inventory.Gold);
            inventory.OnGoldChanged += (oldValue, newValue) =>
            {
                goldText.SetText("GOLD : " + newValue);
            };
        }
    }
}
