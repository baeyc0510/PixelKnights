/*
 * Class: UI_ItemDescription
 * Author: Yuchan Bae
 * Created: 2024년 4월 18일 목요일
 * Description: (Write DESCRIPTION)
 */

using Item;
using TMPro;
using UnityEngine.UI;

namespace UI.Inventory
{
    public class UI_ItemDescription : UIBase
    {
        private Image _itemImage = null;
        private TMP_Text _itemNameText = null;
        private TMP_Text _descriptionText = null;

        private void Awake()
        {
            _itemImage = GetChildComponent<Image>("Image_ItemImage");
            _itemNameText = GetChildComponent<TMP_Text>("Text_ItemName");
            _descriptionText = GetChildComponent<TMP_Text>("Text_Description");
        }

        public void SetContents(ItemInstance itemInstance)
        {
            if (itemInstance == null)
            {
                return;
            }

            ItemData itemData = itemInstance.Data;
            _itemImage.sprite = itemData.ItemSprite;
            _itemImage.raycastTarget = false;
            
            _itemNameText.text = itemData.ItemName;
            _itemNameText.raycastTarget = false;
            
            _descriptionText.text = itemData.DescriptionText;
            _descriptionText.raycastTarget = false;
        }
    }
}