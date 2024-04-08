/*
 * Class: ItemInstance
 * Author: Yuchan Bae
 * Created: 2024년 4월 8일 월요일
 * Description: (Write DESCRIPTION)
 */

namespace Item
{
    public class ItemInstance
    {
        private ItemData _data;
        public ItemData Data { get { return _data; } }
        public ItemSaveData SaveData = new ItemSaveData();

        #region ItemInfo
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
        #endregion ItemInfo
        
        public void Init(ItemData itemData)
        {
            _data = itemData;
            ItemId = itemData.ItemId;
        }

        public virtual void UseItem()
        {
            
        }
    }
}