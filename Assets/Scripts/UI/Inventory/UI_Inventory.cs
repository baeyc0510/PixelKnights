/*
 * Class: UI_Inventory
 * Author: Yuchan Bae
 * Created: 2024년 4월 17일 수요일
 * Description: 인벤토리 UI 클래스
 */

using InventorySystem;
using Item;
using Sound;
using Stages;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Utils;

namespace UI.Inventory
{
    public class UI_Inventory : UIBase
    {
        public UI_GrabPoint GrabPoint;
        public GameObject ItemSlotPrefab;
        public int MaxSlotNumber = 20;
        public GameObject GrabbedItemPrefab;

        private RectTransform _rectTransform;
        private InventoryComponent _inventory;
        private List<UI_ItemSlot> _itemSlots = new List<UI_ItemSlot>();
        private Image _grabbedImage;

        private TMP_Text _goldText;
        protected override void Awake()
        {
            base.Awake();
            _rectTransform = GetComponent<RectTransform>();
            
            InitSlots();
            Transform goldPanel = gameObject.transform.Find("Panel_Gold");
            _goldText = goldPanel.GetComponentInChildren<TMP_Text>();
            
        }

        public void InitInventory(InventoryComponent inventoryComponent)
        {
            if (inventoryComponent != null)
            {
                _inventory = inventoryComponent;
                BindCallbackToInventoryChanged(inventoryComponent);    
            }
        }
        
        public void InitSlots()
        {
            Transform slotPanel = gameObject.transform.Find("Panel_Slots");
            _itemSlots.Clear();
            
            for (int i = 0; i < MaxSlotNumber; i++)
            {
                GameObject go = GameObject.Instantiate(ItemSlotPrefab, slotPanel);
                // Bind Events
                UI_EventHandler.BindEvent(go,OnItemSlotClicked,EUIEventType.Click);
                UI_EventHandler.BindEvent(go,OnItemSlotPointerUp, EUIEventType.PointerUp);
                UI_EventHandler.BindEvent(go,OnItemSlotPointerDown, EUIEventType.PointerDown);
                UI_EventHandler.BindEvent(go,OnItemSlotPointerEnter, EUIEventType.PointerEnter);
                UI_EventHandler.BindEvent(go,OnItemSlotPointerExit, EUIEventType.PointerExit);
                
                // Init Slot Instance
                UI_ItemSlot itemSlot = go.AddOrGetComponent<UI_ItemSlot>();
                itemSlot.SlotIndex = i;
                itemSlot.SlotItem = null;
                _itemSlots.Add(itemSlot);
            }

            _itemDescriptionPrefabName = _itemSlots[0]?.ItemDescriptionPrefab?.name;

            {
                GameObject go = Instantiate(GrabbedItemPrefab, gameObject.transform);
                go.name = "Grabbed Item";
                _grabbedImage = go.AddOrGetComponent<Image>();
                go.SetActive(false);
            }
        }

        private bool IsValidSlot(int slotIndex)
        {
            return (slotIndex >= 0 && slotIndex < MaxSlotNumber);
        }
        
        private void SetSlotItem(ItemInstance itemInstance)
        {
            if (IsValidSlot(itemInstance.SlotIndex))
            {
                _itemSlots[itemInstance.SlotIndex].SlotItem = itemInstance;    
            }
        }

        private void SetSlotEmpty(int slotIndex)
        {
            if (IsValidSlot(slotIndex))
            {
                _itemSlots[slotIndex].SlotItem = null;
            }
        }

        private bool HasItem(int slotIndex)
        {
            if (!IsValidSlot(slotIndex))
            {
                return false;
            }

            return _itemSlots[slotIndex].SlotItem != null;
        }
        
        private void BindCallbackToInventoryChanged(InventoryComponent inventoryComponent)
        {
            inventoryComponent.OnInventoryChanged += (index) =>
            {
                ItemInstance item = inventoryComponent.GetItemInstanceInSlot(index);
                
                if (item != null)
                {
                    SetSlotItem(item);
                }
                else
                {
                    SetSlotEmpty(index);
                }
            };

            inventoryComponent.OnGoldChanged += (oldValue, newValue) =>
            {
                _goldText.text = newValue.ToString();
            };
        }

        public void UpdateInventory()
        {
            if (_inventory != null)
            {
                for (int i = 0; i < MaxSlotNumber; i++)
                {
                    ItemInstance item = _inventory.GetItemInstanceInSlot(i);

                    if (item != null)
                    {
                        SetSlotItem(item);
                    }
                    else
                    {
                        SetSlotEmpty(i);
                    }
                }
            }
        }

        public float DoubleClickTimeLimit = 0.3f;
        private float _lastClickedTime;
        private int _grabbedSlot = -1;
        private int _slotUnderMouse = -1;

        private bool _doubleClicked = false;
        private int _lastSelectedSlot = -1;
        
        private string _itemDescriptionPrefabName = String.Empty;
        
        // ~Begin UI_EventHandler Interface
        private void OnItemSlotClicked(PointerEventData eventData)
        {

        }

        private void OnItemSlotPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerPress == null)
            {
                Debug.Log("pointerPress is null");
                return;
            }
            
            if (!eventData.pointerPress.TryGetComponent(out UI_ItemSlot selectedSlot) || _inventory == null)
            {
                return;
            }
            int selectedSlotIndex = selectedSlot.SlotIndex;
            
            if (HasItem(_grabbedSlot))
            {
                List<RaycastResult> results = new List<RaycastResult>();
                EventSystem.current.RaycastAll(eventData, results);
                
                if (results.Count == 0)
                {
                    //맵에 아이템을 버림
                    ItemInstance itemToDrop = _itemSlots[_grabbedSlot].SlotItem;
                    itemToDrop.Owner = null;
                    StageBase currentStage = Managers.Gameplay.GetCurrentStage();
                    Vector3 spawnPosition = _inventory.transform.position + new Vector3(0.0f, 0.1f, 0.0f);

                    SceneItemObject droppedItem = GameplayLibrary.SpawnItem(currentStage, itemToDrop,spawnPosition );
                    droppedItem.ItemRigidbody.AddForce(new Vector2(0,1),ForceMode2D.Impulse);
                    
                    _grabbedSlot = -1;
                    _grabbedImage.sprite = null;
                    _grabbedImage.gameObject.SetActive(false);
                    return;
                }
                
                if (_grabbedSlot != _slotUnderMouse && IsValidSlot(_slotUnderMouse))
                {
                    // 그랩된 아이템을 _slotUnderMouse 슬롯에 놓는다.
                    ItemInstance grabbed = _itemSlots[_grabbedSlot].SlotItem;
                    ItemInstance underMouse = _itemSlots[_slotUnderMouse].SlotItem;
                    if (grabbed != null)
                    {
                        grabbed.SlotIndex = _slotUnderMouse;
                    }

                    if (underMouse != null)
                    {
                        underMouse.SlotIndex = _grabbedSlot;
                    }
                    
                    _inventory.SetSlotEmpty(_grabbedSlot);
                    _inventory.SetSlotEmpty(_slotUnderMouse);

                    _inventory.TryAddItem(grabbed);
                    _inventory.TryAddItem(underMouse);
                    _lastSelectedSlot = -1;
                }
                else if (_doubleClicked)
                {
                    if (_inventory.GetItemGroupInSlot(selectedSlotIndex) == EItemGroup.Equipment)
                    {
                        Managers.SoundManager.PlaySound(ESoundName.UI_EquipItem);
                    }
                    // 아이템 더블 클릭
                    _inventory.UseItemInSlot(selectedSlotIndex);
                    _doubleClicked = false;
                    _lastSelectedSlot = -1;
                    Destroy(_itemSlots[selectedSlotIndex].ItemDescriptionObject);
                }
                _grabbedSlot = -1;
                _grabbedImage.sprite = null;
                _grabbedImage.gameObject.SetActive(false);
            }
        }
        private void OnItemSlotPointerDown(PointerEventData eventData)
        {
            if (_inventory == null)
            {
                return;
            }
            GameObject pressed = eventData.pointerPressRaycast.gameObject;
            UI_ItemSlot selectedSlot = pressed != null ? pressed.GetComponentInParent<UI_ItemSlot>() : null;
            
            if (selectedSlot == null)
            {
                _lastSelectedSlot = -1;
                return;
            }

            int selectedSlotIndex = selectedSlot.SlotIndex;
            
            
            if (HasItem(selectedSlotIndex))
            {
                if (_lastSelectedSlot == selectedSlotIndex)
                {
                    _doubleClicked = true;
                }
                // 아이템 그랩
                _grabbedSlot = selectedSlotIndex;
                _grabbedImage.sprite = _itemSlots[selectedSlotIndex].ItemImage.sprite;
                
                
                if (!_doubleClicked)
                {
                    _lastClickedTime = Time.time;
                }
                
                if (Time.time - _lastClickedTime > DoubleClickTimeLimit)
                {
                    _doubleClicked = false;
                    _lastClickedTime = Time.time;
                }
            }

            _lastSelectedSlot = selectedSlotIndex;
        }

        private void OnItemSlotPointerEnter(PointerEventData eventData)
        {
            if (!eventData.pointerEnter.transform.parent.TryGetComponent(out UI_ItemSlot enteredSlot))
            {
                return;
            }
            _slotUnderMouse = enteredSlot.SlotIndex;
        }

        private void OnItemSlotPointerExit(PointerEventData eventData)
        {
            _slotUnderMouse = -1;
        }
        // ~End UI_EventHandler Interface

        private void Update()
        {
            if (HasItem(_grabbedSlot))
            {
                if (_grabbedImage.IsActive())
                {
                    _grabbedImage.transform.position = Input.mousePosition;
                }
                else if(_grabbedSlot != _slotUnderMouse)
                {
                    _grabbedImage.gameObject.SetActive(true);
                }
            }
        }

        private void OnEnable()
        {
            Managers.SoundManager.PlaySound(AddressTable.SoundAddress("Inventory"), ESoundType.SFX);
        }

        private void OnDisable()
        {
            _lastSelectedSlot = -1;
            _doubleClicked = false;
            _grabbedSlot = -1;
            _grabbedImage.sprite = null;
            _grabbedImage.gameObject.SetActive(false);
        }
    }
}