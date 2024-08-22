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
using Interaction;
using Sound;
using System.Collections.Generic;
using UI;
using UI.Inventory;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Controller
{
    public class PlayerController : ControllerBase
    {
        public PlayerBase PlayerCharacter { get; protected set; }
        private DefaultInputs _input;
        public DefaultInputs PlayerInput => _input;

        // UI
        public UIInputConfig UI_InputConfig;
        public GameObject PlayerDamagePrefab;
        public GameObject EnemyDamagePrefab;
        public GameObject GoldUIPrefab;
        private UI_HUD _hud;
        
        // Ability
        protected AbilitySystemComponent CharacterASC;

        public AbilityInputConfig Ability_InputConfig;

        protected override bool Initialize()
        {
            base.Initialize();
            PlayerCharacter = Character as PlayerBase;
            _input = new DefaultInputs();
            CharacterASC = Character.GetAbilitySystemComponent();
            
            Managers.Gameplay.SetPlayer(this);
            return true;
        }

        
        protected override void OnEnable()
        {
            base.OnEnable();

            Manager_Input inputManager = Managers.InputManager;
            inputManager.Enable("Gameplay");
            
            BindUIInputs();
            BindAbilityInputs();
        }

        private void BindUIInputs()
        {
            // Bind UI Inputs
            if (UI_InputConfig != null)
            {
                foreach (UIInputInfo uiInputInfo in UI_InputConfig.UIInputInfos)
                {
                    Managers.UIManager.AddUI(uiInputInfo.UIPrefab);
                    string uiName = uiInputInfo.UIPrefab.name;
                    
                    Managers.InputManager.BindActionPerformed("Gameplay",uiInputInfo.InputAction,(context) =>
                    {
                        if(!Managers.UIManager.IsInScene(uiName))
                        {
                            Managers.UIManager.ShowUI(uiInputInfo.UIPrefab);
                            Managers.SoundManager.PlaySound(ESoundName.UI_Open);
                        }
                        else
                        {
                            Managers.UIManager.HideUI(uiName);
                            Managers.SoundManager.PlaySound(ESoundName.UI_Close);
                        }
                    });
                }
            }
        }

        public void CloseAllUI()
        {
            if (UI_InputConfig != null)
            {
                foreach (UIInputInfo uiInputInfo in UI_InputConfig.UIInputInfos)
                {
                    string uiName = uiInputInfo.UIPrefab.name;
                    Managers.UIManager.HideUI(uiName);
                }
            }
        }

        private void BindAbilityInputs()
        {
            if (Ability_InputConfig != null)
            {
                foreach (AbilityInputInfo abilityInputInfo in Ability_InputConfig.AbilityInputInfos)
                {
                    EGameplayTag abilityTag = abilityInputInfo.AbilityTag;
                    
                    Managers.InputManager.BindActionPerformed("Gameplay",abilityInputInfo.InputAction, (context) =>
                    {
                        if (CharacterASC != null)
                        {
                            CharacterASC.AbilityInputTagPressed(abilityTag,context);
                        }
                    });
                    Managers.InputManager.BindActionCanceled("Gameplay",abilityInputInfo.InputAction, (context) =>
                    {
                        if (CharacterASC != null)
                        {
                            CharacterASC.AbilityInputTagReleased(abilityTag, context);
                        }
                    });
                }
            }
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            _input.Disable();
        }
        // Temp
        protected override void Start()
        {
            base.Start();

            _hud = Managers.UIManager.GetUI<UI_HUD>();
            BindVitalUI();
            BindSKillSlotUI();
            BindInventoryUI();
        }
        
        //Temp
        private void BindInventoryUI()
        {
            IInventoryInterface inventoryInterface = PlayerCharacter;
            InventoryComponent inventory = inventoryInterface?.GetInventory();
            {
                if(Managers.UIManager.GetUI<UI_Inventory>() is {} inventoryUI)
                {
                    inventoryUI.InitInventory(inventory);
                }
            }
            {
                if (Managers.UIManager.GetUI<UI_Equipments>() is { } equipmentsUI)
                {
                    equipmentsUI.InitInventory(Character);
                }
            }
        }

        private void BindVitalUI()
        {
            // 체력 UI 바인딩
            UI_SlideBar healthBar = _hud.Vital.PlayerHealthBar;
            TMP_Text vitalText = _hud.Vital.VitalText;

            PlayerCharacter.GetAttributeSet().GetAttribute(EAttributeDef.Health).OnAttributeValueChanged += (oldValue, currentValue) =>
            {
                if (healthBar != null)
                {
                    healthBar.CurrentValue = currentValue;    
                }

                if(vitalText != null) 
                {
                    vitalText.text = $"{(int)PlayerCharacter.CurrentHealth} / {(int)PlayerCharacter.MaxHealth}";
                }

            };
            PlayerCharacter.GetAttributeSet().GetAttribute(EAttributeDef.MaxHealth).OnAttributeValueChanged += (oldValue, currentValue) =>
            {
                if (healthBar != null)
                {
                    healthBar.MaxValue = currentValue;
                }

                if (vitalText != null)
                {
                    vitalText.text = $"{(int)PlayerCharacter.CurrentHealth} / {(int)PlayerCharacter.MaxHealth}";
                }
            };
            
            healthBar.CurrentValue = PlayerCharacter.CurrentHealth;
            healthBar.MaxValue = PlayerCharacter.MaxHealth;
        }
        
        private void BindSKillSlotUI()
        {

            UI_SkillHUD skillHUD = _hud.SkillHUD;
            
            if (skillHUD != null)
            {
                List<AbilityActivationInfo> skills = new List<AbilityActivationInfo>
                {
                    CharacterASC.GetActivationInfo(CharacterASC.GetFirstSpecByTag(EGameplayTag.Ability_Active_Dash)),
                    CharacterASC.GetActivationInfo(CharacterASC.GetFirstSpecByTag(EGameplayTag.Ability_Active_Guard)),
                    CharacterASC.GetActivationInfo(CharacterASC.GetFirstSpecByTag(EGameplayTag.Ability_Active_Attack_Ultimate))
                };
                
                skillHUD.Init(skills);
            }
            
        }


        public GameObject ShowDamageText(ECharacterType characterType, Vector3 position,float totalDamage)
        {
            GameObject go = null;
            if (characterType == ECharacterType.Player)
            {
                go =Instantiate (PlayerDamagePrefab,  position, Quaternion.identity);    
            }
            else
            {
                go =Instantiate (EnemyDamagePrefab,  position, Quaternion.identity);    
            }
                
            if (go.TryGetComponent<UI_FloatingText>(out var floatingText))
            {
                floatingText.SetTextAndPlay(((int)totalDamage).ToString());
            }

            return go;
        }
        public void ShowDropGoldAnimation(int droppedGold)
        {
            if (GoldUIPrefab != null)
            {
                GameObject go = GameObject.Instantiate(GoldUIPrefab, Character.transform.position + new Vector3(0.3f,0.3f,0f), Quaternion.identity);
                UI_FloatingText floatingText = go.GetComponentInChildren<UI_FloatingText>();
                floatingText.SetTextAndPlay("+"+droppedGold.ToString(),"DropGoldAnim");
            }
        }
    }
}
