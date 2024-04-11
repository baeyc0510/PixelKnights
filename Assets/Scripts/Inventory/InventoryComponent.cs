/*
 * Class: InventoryComponent
 * Author: Yuchan Bae
 * Created: 2024년 4월 1일 월요일
 * Description: 캐릭터가 소유하는 인벤토리 컴포넌트
 */

using System.Collections.Generic;
using System.Linq;
using Item;
using UnityEngine;

namespace Inventory
{
    public class InventoryComponent : MonoBehaviour
    {
        private long _gold = 0;

        public delegate void OnGoldChangedSignature(float oldValue, float newValue);

        public OnGoldChangedSignature OnGoldChanged = null;

        public long Gold
        {
            get { return _gold; }
            set
            {
                if (value != _gold)
                {
                    float oldValue = _gold;
                    _gold = value;
                    OnGoldChanged?.Invoke(oldValue, _gold);
                }
            }
        }

        public delegate void OnInventoryChangedSignature(int slotIndex);

        public OnInventoryChangedSignature OnInventoryChanged;
        
        private Dictionary<int, ItemInstance> _itemList;

        public void UseItemInSlot(int slotIndex)
        {
            if(_itemList.TryGetValue(slotIndex,out var instance))
            {
                instance.UseItem();
                instance.StackCount--;
                OnInventoryChanged?.Invoke(slotIndex);
            }
        }

        public void UseItemFromId(int itemId)
        {
            var found = _itemList.FirstOrDefault((item => item.Value.ItemId == itemId));
            if (!found.Equals(default(KeyValuePair<int,ItemInstance>)))
            {
                UseItemInSlot(found.Key);
            }
        }

        public ItemInstance GetItemInstanceInSlot(int slotIndex)
        {
            if (_itemList.TryGetValue(slotIndex,out var instance))
            {
                return instance;
            }
            return null;
        }

        public void SetSlotEmpty(int slotIndex)
        {
            if (_itemList.ContainsKey(slotIndex))
            {
                _itemList.Remove(slotIndex);
            }
        }
        
    }
}