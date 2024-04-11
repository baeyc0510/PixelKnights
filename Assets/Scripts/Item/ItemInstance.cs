/*
 * Class: ItemInstance
 * Author: Yuchan Bae
 * Created: 2024년 4월 8일 월요일
 * Description: (Write DESCRIPTION)
 */

using Inventory;
using UnityEngine;

namespace Item
{
    public class ItemInstance
    {
        private ItemData _data;
        public ItemData data { get { return _data; } }
        public ItemSaveData SaveData = new ItemSaveData();
        public SceneObject Owner;
        
        public int ItemId
        {
            get
            {
                return SaveData.ItemId;
            }
            private set
            {
                SaveData.ItemId = value;
            }
        }
        public int ItemLevel
        {
            get
            {
                return SaveData.ItemLevel;
            }
            set
            {
                SaveData.ItemLevel = value;
            }
        }
        public int StackCount
        {
            get
            {
                return SaveData.StackCount;
            }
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
            get
            {
                return SaveData.SlotIndex;
            }
            set
            {
                SaveData.SlotIndex = value;
            }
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
            
        }
    }
}