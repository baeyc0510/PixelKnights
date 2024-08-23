/*
 * Class: ItemInstance
 * Author: Yuchan Bae
 * Created: 2024년 4월 8일 월요일
 * Description: 아이템 인스턴스의 최상위 클래스
 */

using System.Collections.Generic;
using AbilitySystem;
using AbilitySystem.Effect;
using Interaction;
using InventorySystem;
using UnityEngine;

namespace Item
{
    public class ItemInstance
    {
        private ItemData _data;
        public ItemData Data { get { return _data; } }
        public ItemSaveData SaveData = new ItemSaveData();
        private SceneObject _owner;
        
        protected List<EffectHandle> ItemEffectHandles = new List<EffectHandle>();

        public SceneObject Owner
        {
            get => _owner;
            set
            {
                if (_owner != null && _owner != value)
                {
                    if (Owner is IInventoryInterface inventoryInterface)
                    {
                        inventoryInterface.GetInventory().SetSlotEmpty(SlotIndex);
                    }
                }

                _owner = value;
            }
        }
        public int ItemId
        {
            get => SaveData.ItemId;
            private set => SaveData.ItemId = value;
        }
        public int ItemLevel
        {
            get => SaveData.ItemLevel;
            set => SaveData.ItemLevel = value;
        }
        public int StackCount
        {
            get => SaveData.StackCount;
            set
            {
                if (value <= 0 && Owner != null)
                {
                    if (Owner is IInventoryInterface inventoryInterface)
                    {
                        inventoryInterface.GetInventory().SetSlotEmpty(SlotIndex);
                    }
                }
                SaveData.StackCount = value;
            }
        }
        public int SlotIndex
        {
            get => SaveData.SlotIndex;
            set => SaveData.SlotIndex = value;
        }
        
        public void Init(ItemData itemData)
        {
            _data = itemData;
            ItemId = itemData.ItemId;
        }
        
        public void UseItem()
        {
            if (StackCount <= 0)
            {
                Debug.Log($"Owner {Owner?.name} is trying to use item_{ItemId} out of count");
                return;
            }
            UseItem_Implement();
        }

        
        protected virtual void UseItem_Implement()
        {
            if (Owner is not IAbilitySystemInterface ASI)
            {
                return;
            }

            AbilitySystemComponent ASC = ASI.GetAbilitySystemComponent();
            if (Data.ItemEffects.Count > 0)
            {
                foreach (var effectData in Data.ItemEffects)
                {
                    EffectHandle handle = ASC.ApplyEffect(effectData);
                    if (effectData.DurationPolicy != EEffectDurationPolicy.Instant)
                    {
                        ItemEffectHandles.Add(handle);
                    }
                }
            }

            foreach (var abilityGrantInfo in Data.AbilitiesToGrant)
            {
                ASC.GiveAbility(abilityGrantInfo.AbilityToGrant,abilityGrantInfo.AbilityGrantPolicy);
            }
        }
    }
}