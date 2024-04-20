/*
 * Class: PlayerController
 * Author: Yuchan Bae
 * Created: 2024년 3월 28일 금요일
 * Description: 플레이어 캐릭터의 조작을 담당하는 클래스
 */

using System;
using AbilitySystem;
using Character;
using Character.Player;
using Inventory;
using TMPro;
using Inputs;
using Interaction;
using UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Controller
{
    public class PlayerController : ControllerBase
    {
        protected PlayerBase PlayerCharacter = null;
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
            PlayerCharacter = Character as PlayerBase;
            _input = new DefaultInputs();
            CharacterASC = Character.GetAbilitySystemComponent();
        }
        private void OnEnable()
        {
            // Inputs
            //_input.Enable();
            // _input.DefaultContext.Move.performed += OnMove;
            // _input.DefaultContext.Move.canceled += OnCancelMove;

            Manager_Input inputManager = Managers.InputManager;
            inputManager.Enable("DefaultContext");
            inputManager.BindActionPerformed(EInputAction.Move,OnMove);
            inputManager.BindActionCanceled(EInputAction.Move,OnCancelMove);
            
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
                    Managers.UIManager.AddUI(uiInputInfo.UIPrefab);
                    string uiName = uiInputInfo.UIPrefab.name;
                    
                    Managers.InputManager.BindActionPerformed(uiInputInfo.InputAction,(context) =>
                    {
                        if(!Managers.UIManager.IsInScene(uiName))
                        {
                            Managers.UIManager.ShowUI(uiInputInfo.UIPrefab);
                        }
                        else
                        {
                            Managers.UIManager.HideUI(uiName);
                        }
                    });
                }
            }
        }

        private void BindAbilityInputs()
        {
            if (Ability_InputConfig != null)
            {
                foreach (var abilityInputInfo in Ability_InputConfig.AbilityInputInfos)
                {
                    EGameplayTag abilityTag = abilityInputInfo.AbilityTag;
                    
                    Managers.InputManager.BindActionPerformed(abilityInputInfo.InputAction, (context) =>
                    {
                        if (CharacterASC != null)
                        {
                            CharacterASC.AbilityInputTagPressed(abilityTag,context);
                        }
                    });
                    Managers.InputManager.BindActionCanceled(abilityInputInfo.InputAction, (context) =>
                    {
                        if (CharacterASC != null)
                        {
                            CharacterASC.AbilityInputTagReleased(abilityTag, context);
                        }
                    });
                }
            }
        }
        private void OnDisable()
        {
            _input.Disable();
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
            Transform healthBarTransform = UIRoot.transform.Find("UI_HUD/Vital/HealthBar");
            UI_SlideBar healthBar = healthBarTransform.GetComponent<UI_SlideBar>();

            PlayerCharacter.GetAttributeSet().GetAttribute(EAttributeDef.Health).OnAttributeValueChanged += (oldValue, currentValue) =>
            {
                if (healthBar != null)
                {
                    healthBar.CurrentValue = currentValue;    
                }
            };
            PlayerCharacter.GetAttributeSet().GetAttribute(EAttributeDef.MaxHealth).OnAttributeValueChanged += (oldValue, currentValue) =>
            {
                if (healthBar != null)
                {
                    healthBar.MaxValue = currentValue;
                }
            };
            
            healthBar.CurrentValue = PlayerCharacter.CurrentHealth;
            healthBar.MaxValue = PlayerCharacter.MaxHealth;

            // 골드 UI 바인딩
            Transform goldTransform = UIRoot.transform.Find("UI_HUD/Gold");
            TMP_Text goldText = goldTransform.GetComponent<TMP_Text>();

            IInventoryInterface inventoryInterface = PlayerCharacter as IInventoryInterface;
            InventoryComponent inventory = inventoryInterface?.GetInventory();

            if (inventory != null)
            {
                goldText.SetText("GOLD : "+ inventory.Gold);
                inventory.OnGoldChanged += (oldValue, newValue) =>
                {
                    goldText.SetText("GOLD : " + newValue);
                };
            }
            
            {
                if(Managers.UIManager.GetUI("UI_Inventory") is {} go)
                {
                    if (go.GetComponent<UI_Inventory>() is { } inventoryUI)
                    {
                        inventoryUI.InitInventory(inventory);
                    }
                }
            }
                
            {
                if (Managers.UIManager.GetUI("UI_Equipments") is { } go)
                {
                    if (go.GetComponent<UI_Equipments>() is { } equipmentsUI)
                    {
                        equipmentsUI.InitInventory(inventory);
                    }
                }
            }

            BindSKillSlotUI(1,"TestAbility");
            BindSKillSlotUI(2,"TestAbility2");
            
        }
        
        //Temp
        public void BindSKillSlotUI(int slotIndex, string specName)
        {
            Transform skillSlot = UIRoot.transform.Find($"UI_HUD/Skills/SkillSlot{slotIndex}");
            UI_SkillSlot slot = skillSlot.GetComponent<UI_SkillSlot>();

            AbilitySpec testSpec = CharacterASC.GetFirstSpecByName(specName);
            slot.SetSkill(CharacterASC.GetActivationInfo(testSpec));
        }
    }
}
