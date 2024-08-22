/*
 * Class: UI_ItemSlot
 * Author: Yuchan Bae
 * Created: 오후 9:48:36
 * Description: 아이템 슬롯 UI 클래스
 */

using Item;
using System;
using TMPro;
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
        private int _slotIdx;
        public int SlotIndex
        {

            get { return _slotIdx; }
            set 
            {
                OnSlotIdxChanged(value);
                _slotIdx = value;
            }

        }
        private RectTransform _rectTransform = null;
        private ItemInstance _itemInstance = null;
        [SerializeField] private Image _itemImage;
        [SerializeField] private TMP_Text _amountText;
        public GameObject ItemDescriptionObject => _itemDescription;

        protected override void Awake()
        {
            base.Awake();
            _rectTransform = gameObject.AddOrGetComponent<RectTransform>();
            if (_itemImage == null)
            {
                _itemImage = GetChildComponent<Image>("Image_ItemImage");
            }

            if (_amountText == null)
            {
                _amountText = GetChildComponent<TMP_Text>("Text_ItemAmount");
            }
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
                
                if (value != null)
                {
                    _itemImage.sprite = _itemInstance.Data.ItemSprite;
                    _itemImage.gameObject.SetActive(true);
                    if (value is EquipmentItemInstance)
                    {
                        _amountText.gameObject.SetActive(false);
                    }
                    else
                    {
                        _amountText.text = _itemInstance.StackCount.ToString();
                        _amountText.gameObject.SetActive(true);  
                    }
                }
                else
                {
                    _itemImage.sprite = null;
                    _itemImage.gameObject.SetActive(false);
                    _amountText.text = String.Empty;
                    _amountText.gameObject.SetActive(false);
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

        protected virtual void OnSlotIdxChanged(int idx)
        {

        }
        private void OnItemSlotPointerEnter(PointerEventData eventData)
        {
            if (SlotItem != null && _itemDescription == null && ItemDescriptionPrefab != null)
            {
                _itemDescription = Instantiate(ItemDescriptionPrefab, transform.root);
                _itemDescription.AddOrGetComponent<UI_ItemDescription>().SetContents(SlotItem);
                RectTransform  descriptionRect = _itemDescription.GetComponent<RectTransform>();
               
                // _rectTransform의 월드 좌표를 스크린 좌표로 변환
                Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(null, _rectTransform.position);
                
                // 아이템 슬롯의 월드 좌표를 스크린 좌표로 변환하여 UI를 해당 위치에 표시
                Vector2 anchoredPosition;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    CanvasRectTransform, screenPoint, RootCanvas.worldCamera, out anchoredPosition);
                
                // 아이템 설명 UI 위치 설정
                anchoredPosition += new Vector2(descriptionRect.rect.width/2.0f, -descriptionRect.rect.height / 2.0f);
                descriptionRect.anchoredPosition = ClampToCanvas(anchoredPosition,descriptionRect);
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