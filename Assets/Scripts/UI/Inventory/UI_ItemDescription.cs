/*
 * Class: UI_ItemDescription
 * Author: Yuchan Bae
 * Created: 2024년 4월 18일 목요일
 * Description: (Write DESCRIPTION)
 */

using AbilitySystem;
using AbilitySystem.Effect;
using Item;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Inventory
{
    public class UI_ItemDescription : UIBase
    {
        public Image ItemImage;
        public TMP_Text ItemNameText;
        public TMP_Text ItemStatText;
        public TMP_Text DescriptionText;

        private void Awake()
        {
        }

        public void SetContents(ItemInstance itemInstance)
        {
            if (itemInstance == null)
            {
                return;
            }

            ItemData itemData = itemInstance.Data;
            if (itemData == null)
            {
                return;
            }
            
            ItemImage.sprite = itemData.ItemSprite;
            ItemImage.raycastTarget = false;
            
            ItemNameText.text = itemData.ItemName;
            ItemNameText.raycastTarget = false;

            if (itemInstance is EquipmentItemInstance equipment)
            {
                float atkAdd = 0.0f;
                float armorAdd = 0.0f;
                float healthAdd = 0.0f;
                
                float atkMult = 1.0f;
                float armorMult = 1.0f;
                float healthMult = 1.0f;

                foreach (EffectData effect in itemInstance.Data.ItemEffects)
                {
                    if (effect.DurationPolicy != EEffectDurationPolicy.Infinite)
                    {
                        break;
                    }

                    foreach (EffectModifier modifier in effect.Modifiers)
                    {
                        if (modifier.EffectCalcType == EEffectCalcType.SetFloatMagnitude &&
                            modifier.ModifierOp == EModifierOp.Add)
                        {
                            switch (modifier.AttributeDef)
                            {
                                case EAttributeDef.AttackPower : atkAdd += modifier.FloatMagnitude;
                                    break;
                                case EAttributeDef.Armor : armorAdd += modifier.FloatMagnitude;
                                    break;
                                case EAttributeDef.MaxHealth : healthAdd += modifier.FloatMagnitude;
                                    break;
                            }
                        }

                        if (modifier.EffectCalcType == EEffectCalcType.SetFloatMagnitude &&
                            modifier.ModifierOp == EModifierOp.Multiply)
                        {
                            switch (modifier.AttributeDef)
                            {
                                case EAttributeDef.AttackPower : atkMult *= modifier.FloatMagnitude;
                                    break;
                                case EAttributeDef.Armor : armorMult *= modifier.FloatMagnitude;
                                    break;
                                case EAttributeDef.MaxHealth : healthMult *= modifier.FloatMagnitude;
                                    break;
                            }
                        }
                    }
                }

                string statText = String.Empty;

                if (!Mathf.Approximately(atkAdd,0.0f))
                {
                    statText += $" 공격력: {atkAdd}";
                }
                if (!Mathf.Approximately(atkMult,1.0f))
                {
                    statText += $" 공격력: {(atkMult-1.0f)*100}%";
                }
                
                if (!Mathf.Approximately(armorAdd,0.0f))
                {
                    statText += $" 방어력: {armorAdd}";
                }
                if (!Mathf.Approximately(armorMult,1.0f))
                {
                    statText += $" 방어력: {(armorMult-1.0f)*100}%";
                }
                
                if (!Mathf.Approximately(healthAdd,0.0f))
                {
                    statText += $" 체력: {healthAdd}";
                }
                if (!Mathf.Approximately(healthMult,1.0f))
                {
                    statText += $" 체력: {(healthMult-1.0f)*100}%";
                }

                ItemStatText.text = statText;
                ItemStatText.raycastTarget = false;    
            }
            
            DescriptionText.text = itemData.DescriptionText;
            DescriptionText.raycastTarget = false;
        }
    }
}