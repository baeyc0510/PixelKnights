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

            ItemStatText.text = String.Empty;
            ItemStatText.raycastTarget = false;
            
            DescriptionText.text = itemData.DescriptionText;
            DescriptionText.raycastTarget = false;
            
            float atkAdd = 0.0f;
            float armorAdd = 0.0f;
            float maxHealthAdd = 0.0f;
            float reductionAdd = 0.0f;
            float curHealthAdd = 0.0f;
            
            float atkMult = 1.0f;
            float armorMult = 1.0f;
            float maxHealthMult = 1.0f;
            float curHealthMult = 1.0f;
            float reductionMult = 1.0f;
            
            foreach (EffectData effect in itemInstance.Data.ItemEffects)
            {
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
                            case EAttributeDef.MaxHealth : maxHealthAdd += modifier.FloatMagnitude;
                                break;
                            case EAttributeDef.Health : curHealthAdd += modifier.FloatMagnitude;
                                break;
                            case EAttributeDef.DamageReduction : reductionAdd += modifier.FloatMagnitude;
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
                            case EAttributeDef.MaxHealth : maxHealthMult *= modifier.FloatMagnitude;
                                break;
                            case EAttributeDef.Health : curHealthMult *= modifier.FloatMagnitude;
                                break;
                            case EAttributeDef.DamageReduction : reductionMult *= modifier.FloatMagnitude;
                                break;
                        }
                    }
                }
            }
            

            if (itemInstance is EquipmentItemInstance)
            {
                string statText = String.Empty;

                if (!Mathf.Approximately(atkAdd,0.0f))
                {
                    statText += $" 공격력: {atkAdd}\n";
                }
                if (!Mathf.Approximately(atkMult,1.0f))
                {
                    statText += $" 공격력: {(atkMult-1.0f)*100}%\n";
                }
            
                if (!Mathf.Approximately(armorAdd,0.0f))
                {
                    statText += $" 방어력: {armorAdd}\n";
                }
                if (!Mathf.Approximately(armorMult,1.0f))
                {
                    statText += $" 방어력: {(armorMult-1.0f)*100}%\n";
                }
            
                if (!Mathf.Approximately(maxHealthAdd,0.0f))
                {
                    statText += $" 체력: {maxHealthAdd}\n";
                }
                if (!Mathf.Approximately(maxHealthMult,1.0f))
                {
                    statText += $" 체력: {(maxHealthMult-1.0f)*100}%\n";
                }
                if (!Mathf.Approximately(curHealthAdd,0.0f))
                {
                    DescriptionText.text += $"\n 사용시 체력 {curHealthAdd} 회복";
                }
                if (!Mathf.Approximately(curHealthMult,1.0f))
                {
                    DescriptionText.text += $"\n 사용시 현재 체력의 {(curHealthMult-1.0f)*100}% 만큼 체력 증가";
                }
                if (!Mathf.Approximately(reductionAdd,0.0f))
                {
                    statText += $" 받는 데미지 감소: +{reductionAdd}%\n";
                }
                if (!Mathf.Approximately(reductionMult,1.0f))
                {
                    statText += $" 받는 데미지 감소: {(reductionMult-1.0f)*100}% 증가\n";
                }
                ItemStatText.text = statText;
            }
            else
            {
                string statText = String.Empty;

                if (!Mathf.Approximately(atkAdd,0.0f))
                {
                    statText += $"\n 공격력 {atkAdd} 증가";
                }
                if (!Mathf.Approximately(atkMult,1.0f))
                {
                    statText += $"\n 공격력 {(atkMult-1.0f)*100}% 증가";
                }
            
                if (!Mathf.Approximately(armorAdd,0.0f))
                {
                    statText += $"\n 방어력 {armorAdd} 증가";
                }
                if (!Mathf.Approximately(armorMult,1.0f))
                {
                    statText += $"\n 방어력 {(armorMult-1.0f)*100}% 증가";
                }
            
                if (!Mathf.Approximately(maxHealthAdd,0.0f))
                {
                    statText += $"\n 최대 체력 {maxHealthAdd} 증가";
                }
                if (!Mathf.Approximately(maxHealthMult,1.0f))
                {
                    statText += $"\n 최대 체력 {(maxHealthMult-1.0f)*100}% 증가";
                }
                
                if (!Mathf.Approximately(curHealthAdd,0.0f))
                {
                    statText += $"\n 체력 {curHealthAdd} 회복";
                }
                if (!Mathf.Approximately(curHealthMult,1.0f))
                {
                    statText += $"\n 현재 체력의 {(curHealthMult-1.0f)*100}% 만큼 체력 증가";
                }
            
                if (!Mathf.Approximately(reductionAdd,0.0f))
                {
                    statText += $"\n 받는 데미지 {reductionAdd}% 감소";
                }
                if (!Mathf.Approximately(reductionMult,1.0f))
                {
                    statText += $"\n 받는 데미지 감소율 {(reductionMult-1.0f)*100}% 증가";
                }
                DescriptionText.text += statText;
            }
            
        }
    }
}