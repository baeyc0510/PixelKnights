/*
 * Class: UI_Equipments
 * Author: Yuchan Bae
 * Created: 2024년 4월 18일 목요일
 * Description: (Write DESCRIPTION)
 */

using Inventory;
using Item;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using Utils;

namespace UI.Inventory
{
    public class UI_Equipments : UIBase
    {

        [SerializeField] private GameObject _equipmentPrefab;
        [SerializeField] private GameObject _artifactPrefab;

        private InventoryComponent _inventory = null;
        private List<UI_ItemSlot> _equipmentSlots = new List<UI_ItemSlot>();
        private UI_ItemSlot _forceArtifactSlot
        {
            get { return _equipmentSlots[4]; }
        }
        private UI_ItemSlot _protectionArtifactSlot
        {
            get { return _equipmentSlots[5]; }
        }
        private UI_ItemSlot _vigorArtifactSlot 
        {
            get { return _equipmentSlots[6]; }
        }
        private void Awake()
        {
            InitSlots();
        }

        public void InitInventory(InventoryComponent inventoryComponent)
        {
            _inventory = inventoryComponent;
            BindCallbackToInventoryChanged(inventoryComponent);
        }
        
        public void InitSlots()
        {
            Transform equipmentSlotPanel = gameObject.transform.Find("Panel_EquipmentSlots");
            Transform artifactSlotPanel = gameObject.transform.Find("Panel_ArtifactSlots");
            
            for (int i = 100; i < 107; i++)
            {
                GameObject go = null;
                
                if (i < 104)
                {
                    go = GameObject.Instantiate(_equipmentPrefab, equipmentSlotPanel);
                }
                else
                {
                    go = GameObject.Instantiate(_artifactPrefab, artifactSlotPanel);
                }
                
                // Bind Events
                UI_EventHandler.BindEvent(go,OnItemSlotClicked,EUIEventType.Click);
                UI_EventHandler.BindEvent(go,OnItemSlotPointerUp, EUIEventType.PointerUp);
                UI_EventHandler.BindEvent(go,OnItemSlotPointerDown, EUIEventType.PointerDown);
                UI_EventHandler.BindEvent(go,OnItemSlotDrag, EUIEventType.Drag);
                
                // Init Slot Instance
                UI_ItemSlot itemSlot = go.AddOrGetComponent<UI_ItemSlot>();
                itemSlot.SlotIndex = i;
                itemSlot.SlotItem = null;
                _equipmentSlots.Add(itemSlot);
            }
        }
        public bool IsValidSlot(int slotIndex)
        {
            if (slotIndex / 100 > 0)
            {
                slotIndex %= 100;
                return (slotIndex >= 0 && slotIndex < 7);
            }

            return false;
        }
        
        public void SetSlotItem(ItemInstance itemInstance)
        {
            if (IsValidSlot(itemInstance.SlotIndex))
            {
                _equipmentSlots[itemInstance.SlotIndex % 100].SlotItem = itemInstance;    
            }
        }

        public void SetSlotEmpty(int slotIndex)
        {
            if (IsValidSlot(slotIndex))
            {
                _equipmentSlots[slotIndex % 100].SlotItem = null;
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
                for (int i = 0; i < 7; i++)
                {
                    ItemInstance item = _inventory.GetItemInstanceInSlot(100+i);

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
        private void OnItemSlotClicked(PointerEventData eventData)
        {
            UI_ItemSlot selectedSlot = eventData.pointerClick?.GetComponent<UI_ItemSlot>();
            
            if(selectedSlot != null)
            {
                if (_inventory != null)
                {
                    _inventory.UnEquipItem(selectedSlot.SlotIndex);
                }
            }
        }

        private void OnItemSlotPointerUp(PointerEventData eventData)
        {
            
        }
        private void OnItemSlotPointerDown(PointerEventData eventData)
        {
            
        }

        private void OnItemSlotDrag(PointerEventData eventData)
        {
            
        }
        // ~End UI_EventHandler Interface
    }
}