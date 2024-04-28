/*
 * Class: UI_ItemSlot
 * Author: Yuchan Bae
 * Created: 오후 9:48:36
 * Description: 아이템 슬롯 UI 클래스
 */

using Item;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Utils;

namespace UI.Inventory
{
    public class UI_ItemSlot : UIBase
    {
        public GameObject ItemDescriptionPrefab = null;
        private GameObject _itemDescription;
        public int SlotIndex { get; set; }= -1;
        private RectTransform _rectTransform = null;
        private ItemInstance _itemInstance = null;
        private Image _itemImage = null;
        private void Awake()
        {
            _rectTransform = gameObject.AddOrGetComponent<RectTransform>();
            _itemImage = GetChildComponent<Image>("Image_ItemIcon");
            UI_EventHandler.BindEvent(gameObject,OnItemSlotPointerEnter,EUIEventType.PointerEnter);
            UI_EventHandler.BindEvent(gameObject,OnItemSlotPointerExit,EUIEventType.PointerExit);
        }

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
                if (value != null)
                {
                    _itemImage.sprite = _itemInstance.Data.ItemSprite;
                    _itemImage.gameObject.SetActive(true);
                }
                else
                {
                    _itemImage.sprite = null;
                    _itemImage.gameObject.SetActive(false);
                }
            }
        }

        public Image ItemImage
        {
            get
            {
                if (_itemInstance != null)
                {
                    return _itemImage;
                }

                return null;
            }
        }


        private void OnItemSlotPointerEnter(PointerEventData eventData)
        {
            if (SlotItem != null && _itemDescription == null && ItemDescriptionPrefab != null)
            {
                GameObject root = new GameObject("ItemDescription_Root");
                root.transform.SetParent(gameObject.transform);
                Canvas canvas = root.AddComponent<Canvas>();
                canvas.sortingOrder = Root.AddOrGetComponent<Canvas>().sortingOrder + 1;
                canvas.overrideSorting = true;
                
                _itemDescription = Instantiate(ItemDescriptionPrefab, root.transform);
                _itemDescription.AddOrGetComponent<UI_ItemDescription>().SetContents(SlotItem);
                RectTransform rect = _itemDescription.AddOrGetComponent<RectTransform>();
                rect.position = _rectTransform.position;
                rect.localScale = _rectTransform.localScale;
            }
        }
        private void OnItemSlotPointerExit(PointerEventData eventData)
        {
            if (_itemDescription != null)
            {
                Destroy(_itemDescription);
            }
        }

        public void OnItemSlotDrag(PointerEventData eventData)
        {
            
        }

        private void OnDisable()
        {
            if (_itemDescription != null)
            {
                Destroy(_itemDescription);
            }
        }
    }
}