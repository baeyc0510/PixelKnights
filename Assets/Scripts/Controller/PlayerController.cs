/*
 * Class: PlayerController
 * Author: Yuchan Bae
 * Created: 2024년 3월 28일 금요일
 * Description: 플레이어 캐릭터의 조작을 담당하는 클래스
 */

using AbilitySystem;
using Character;
using Character.Player;
using Inventory;
using TMPro;
using Inputs;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Controller
{
    public class PlayerController : ControllerBase
    {
        private DefaultInputs _input = null;
        public DefaultInputs PlayerInput
        {
            get { return _input; }
        }
        
        // UI
        public UIInputConfig UI_InputConfig = null;

        // Ability
        protected AbilitySystemComponent CharacterASC = null;

        public AbilityInputConfig Ability_InputConfig = null;
        protected override void Awake()
        {
            base.Awake();
            _input = new DefaultInputs();
        }
        private void OnEnable()
        {
            // Inputs
            _input.Enable();
            
            _input.DefaultContext.Move.performed += OnMove;
            _input.DefaultContext.Move.canceled += OnCancelMove;
            
            BindUIInputs();
            BindAbilityInputs();
        }


        private AbilitySpec _moveSpec = new AbilitySpec("PlayerMove");
        
        private void OnMove(InputAction.CallbackContext context)
        {
            CharacterASC.AbilityInputPerformed(_moveSpec, context);
        }
        private void OnCancelMove(InputAction.CallbackContext context)
        {
            CharacterASC.AbilityInputCanceled(_moveSpec,context);
        }


        private void BindUIInputs()
        {
            // Bind UI Inputs
            if (UI_InputConfig != null)
            {
                foreach (var uiInputInfo in UI_InputConfig.UIInputInfos)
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

        private void BindAbilityInputs()
        {
            if (Ability_InputConfig != null)
            {
                foreach (var abilityInputInfo in Ability_InputConfig.AbilityInputInfos)
                {
                    InputAction action = _input.FindAction(abilityInputInfo.ActionName);
                    if (action != null)
                    {
                        EGameplayTag abilityTag = abilityInputInfo.AbilityTag;
                        
                        action.performed += (context) =>
                        {
                            if (CharacterASC != null)
                            {
                                CharacterASC.AbilityInputTagPressed(abilityTag,context);
                            }
                        };
                        action.canceled += (context) =>
                        {
                            if (CharacterASC != null)
                            {
                                CharacterASC.AbilityInputTagReleased(abilityTag, context);
                            }
                        };
                    }
                }
            }
        }
        private void OnDisable()
        {
            _input.Disable();
        }

        void OnAttack(InputAction.CallbackContext value)
        {
            if (CharacterASC != null)
            {
                CharacterASC.ActivateAbilityByTag(EGameplayTag.Ability_Active_Attack_Weak);
            }
        }

        void OnJump(InputAction.CallbackContext value)
        {
            CharacterASC.ActivateAbilityByTag(EGameplayTag.Ability_Movement_Jump);
        }
        
        public GameObject UIRoot
        {
            get
            {
                GameObject root = GameObject.Find("UI_Root");
                if (root == null)
                    root = new GameObject { name ="UI_Root"};
                return root;
            }
        }
        // Temp
        protected override void Start()
        {
            base.Start();
            
            // 체력 UI 바인딩
            Transform healthBarTransform = UIRoot.transform.Find("HUD/Vital/HealthBar");
            UI_SlideBar healthBar = healthBarTransform.GetComponent<UI_SlideBar>();

            Character.OnHealthChanged += (value) =>
            {
                healthBar.currentValue = value;
            };

            healthBar.currentValue = Character.CurrentHealth;
            healthBar.maxValue = Character.MaxHealth;

            // 골드 UI 바인딩
            Transform goldTransform = UIRoot.transform.Find("HUD/Gold");
            TMP_Text goldText = goldTransform.GetComponent<TMP_Text>();

            IInventoryInterface inventoryInterface = Character as IInventoryInterface;
            InventoryComponent inventory = inventoryInterface?.GetInventory();

            if (inventory != null)
            {
                goldText.SetText("GOLD : "+ inventory.Gold);
                inventory.OnGoldChanged += (oldValue, newValue) =>
                {
                    goldText.SetText("GOLD : " + newValue);
                };    
            }
            
            CharacterASC = Character.GetAbilitySystemComponent();
            CharacterASC?.ActivateAbility(_moveSpec);
        }

    }
}
