using UnityEngine;

namespace Inventory
{
    public class InventoryComponent
    {
        private long _gold = 0;
        
        public delegate void OnGoldChangedSignature(float oldValue, float newValue);
        public OnGoldChangedSignature OnGoldChanged = null;
        
        public long Gold
        {
            get
            {
                return _gold;
            }
            set
            {
                if (value != _gold)
                {
                    float oldValue = _gold;
                    _gold = value;
                    OnGoldChanged?.Invoke(oldValue,_gold);
                }
            }
        }
        
        // public bool AddItem(ItemBase itemToAdd)
        // {
        //     return false;
        // }
    }
}