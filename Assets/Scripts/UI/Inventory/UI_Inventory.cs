/*
 * Class: UI_Inventory
 * Author: Yuchan Bae
 * Created: 2024년 4월 17일 수요일
 * Description: 인벤토리 UI 클래스
 */

using System;
using System.Collections.Generic;
using Inventory;
using Item;
using UnityEngine;
using UnityEngine.EventSystems;
using Utils;
namespace UI
{
    public class UI_Inventory : UIBase
    {
        public GameObject ItemSlotPrefab;
        public int MaxSlotNumber = 20;
        private InventoryComponent _inventory = null;
        private List<UI_ItemSlot> _itemSlots = new List<UI_ItemSlot>();

        private void Awake()
        {
            InitSlots();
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
                BindEvent(go,OnItemSlotClicked,EUIEventType.Click);
                BindEvent(go,OnItemSlotPointerUp, EUIEventType.PointerUp);
                BindEvent(go,OnItemSlotPointerDown, EUIEventType.PointerDown);
                BindEvent(go,OnItemSlotDrag, EUIEventType.Drag);
                
                // Init Slot Instance
                UI_ItemSlot itemSlot = go.AddOrGetComponent<UI_ItemSlot>();
                itemSlot.SlotIndex = i;
                itemSlot.SlotItem = null;
                _itemSlots.Add(itemSlot);
            }
        }
        public bool IsValidSlot(int slotIndex)
        {
            return (slotIndex >= 0 && slotIndex < MaxSlotNumber);
        }
        
        public void SetSlotItem(ItemInstance itemInstance)
        {
            if (IsValidSlot(itemInstance.SlotIndex))
            {
                _itemSlots[itemInstance.SlotIndex].SlotItem = itemInstance;    
            }
        }

        public void SetSlotEmpty(int slotIndex)
        {
            if (IsValidSlot(slotIndex))
            {
                _itemSlots[slotIndex].SlotItem = null;
            }
        }

        public void BindCallbackToInventoryChanged(InventoryComponent inventoryComponent)
        {
            inventoryComponent.OnInventoryChanged += (int index) =>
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
        
        // ~Begin UI_EventHandler Interface
        public void OnItemSlotClicked(PointerEventData eventData)
        {
            UI_ItemSlot selectedSlot = eventData.pointerClick?.GetComponent<UI_ItemSlot>();
            
            if(selectedSlot != null)
            {
                if (_inventory != null)
                {
                    _inventory.UseItemInSlot(selectedSlot.SlotIndex);
                }
            }
        }

        public void OnItemSlotPointerUp(PointerEventData eventData)
        {
            
        }
        public void OnItemSlotPointerDown(PointerEventData eventData)
        {
            
        }

        public void OnItemSlotDrag(PointerEventData eventData)
        {
            
        }
        // ~End UI_EventHandler Interface
    }
}