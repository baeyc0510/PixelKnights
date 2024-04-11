/*
 * Class: InventoryComponent
 * Author: Yuchan Bae
 * Created: 2024년 4월 1일 월요일
 * Description: 캐릭터가 소유하는 인벤토리 컴포넌트
 */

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