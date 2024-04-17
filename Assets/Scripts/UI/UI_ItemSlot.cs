/*
 * Class: UI_ItemSlot
 * Author: Yuchan Bae
 * Created: 오후 9:48:36
 * Description: 아이템 슬롯 UI 클래스
 */

using Item;
using UnityEngine;

namespace UI
{
    public class UI_ItemSlot : UIBase
    {
        public int SlotIndex = -1;
        private ItemInstance _itemInstance = null;
        public ItemInstance SlotItem
        {
            get
            {
                return _itemInstance;
            }
            set
            {
                _itemInstance = value;
                // ToDo : 아이템 이미지 및 아이템 개수 표시
            }
        }
    }
}