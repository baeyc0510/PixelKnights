/*
 * Class: InventoryComponent
 * Author: Yuchan Bae
 * Created: 2024년 4월 1일 월요일
 * Description: 캐릭터가 소유하는 인벤토리 컴포넌트
 */

using System.Collections.Generic;
using System.Linq;
using Character;
using Item;
using QuestSystem;
using Sound;
using UnityEngine;

namespace Inventory
{
    public class InventoryComponent : InitBase
    {
        private CharacterBase _ownerCharacter;
        public int MaxSlotNumber = 20;
        private long _gold;

        public delegate void OnGoldChangedSignature(float oldValue, float newValue);
        public event OnGoldChangedSignature OnGoldChanged = null;

        public long Gold
        {
            get => _gold;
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

        public event OnInventoryChangedSignature OnInventoryChanged;
        
        private Dictionary<int, ItemInstance> _itemList = new Dictionary<int, ItemInstance>();

        protected override bool Initialize()
        {
            base.Initialize();
            _ownerCharacter = gameObject.GetComponent<CharacterBase>();
            return true;
        }

        private bool IsEquipmentIndex(int slotIndex)
        {
            return slotIndex >= 100 && slotIndex <= 106;
        }
        
        public void UnEquipItem(int slotIndex, int returnIndex = -1)
        {
            if (!IsEquipmentIndex(slotIndex))
            {
                return;
            }
            
            if (_itemList.TryGetValue(slotIndex, out var itemInstance))
            {
                if (itemInstance is EquipmentItemInstance equipmentInstance)
                {
                    returnIndex = returnIndex != -1 ? returnIndex : FindAvailableSlot(equipmentInstance);
                    if (IsValidSlotIndex(returnIndex))
                    {
                        equipmentInstance.UnEquipItem();
                        SetSlotEmpty(slotIndex);
                        equipmentInstance.SlotIndex = returnIndex;
                        TryAddItem(equipmentInstance);
                    }
                }
            }
        }
        
        private bool TryEquipItem(EquipmentItemInstance itemInstance)
        {
            if (itemInstance == null)
            {
                return false;
            }
            
            if (itemInstance.Data.GetItemGroup() == EItemGroup.Equipment)
            {
                int slotIndex = -1;
                switch (itemInstance.Data.ItemType)
                {
                    case EItemType.Weapon :
                        slotIndex = 100;
                        break;
                    case EItemType.Armor_Head :
                        slotIndex = 101;
                        break;
                    case EItemType.Armor_Top :
                        slotIndex = 102;
                        break;
                    case EItemType.Armor_Shoes :
                        slotIndex = 103;
                        break;
                    case EItemType.ForceArtifact :
                        slotIndex = 104;
                        break;
                    case EItemType.ProtectionArtifact :
                        slotIndex = 105;
                        break;
                    case EItemType.VigorArtifact :
                        slotIndex = 106;
                        break;
                }

                if (!IsEquipmentIndex(slotIndex))
                {
                    return false;
                }
                
                SetSlotEmpty(itemInstance.SlotIndex);
                
                // 장착하려는 아이템과 기존 장착된 아이템 바꿔치기
                
                if (_itemList.ContainsKey(slotIndex))
                {
                    UnEquipItem(slotIndex,itemInstance.SlotIndex);
                }
                
                AddToItemList(slotIndex,itemInstance);
                itemInstance.UseItem();
                
                return true;
            }

            return false;
        }
        public void UseItemInSlot(int slotIndex)
        {
            if(_itemList.TryGetValue(slotIndex,out var instance))
            {
                if (instance.Data.GetItemGroup() == EItemGroup.Equipment)
                {
                    if (TryEquipItem(instance as EquipmentItemInstance))
                    {
                        QuestNotify questNotify = new QuestNotify(EQuestConditionType.EquipItem,instance.ItemId,EGameplayTag.Event_EquipItem);
                        Managers.QuestManager.NotifyQuestEvent(questNotify);
                    }
                }
                else
                {
                    instance.UseItem();
                    instance.StackCount--;
                    OnInventoryChanged?.Invoke(slotIndex);
                }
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

        public EItemGroup GetItemGroupInSlot(int slotIndex)
        {
            var item = GetItemInstanceInSlot(slotIndex);
            if (item != null)
            {
                return item.Data.GetItemGroup();
            }

            return EItemGroup.None;
        }

        public void SetSlotEmpty(int slotIndex)
        {
            if (_itemList.ContainsKey(slotIndex))
            {
                RemoveFromItemList(slotIndex);
            }
        }

        public int FindAvailableSlot(ItemInstance itemInstance)
        {
            int found = -1;
            for (int i = 0; i < MaxSlotNumber; i++)
            {
                if (_itemList.TryGetValue(i, out var exists))
                {
                    if (exists.ItemId == itemInstance.ItemId
                        && (exists.StackCount + itemInstance.StackCount <= exists.Data.MaxStackSize))
                    {
                        return i;
                    }
                }
                else if (found == -1)
                {
                    found = i;
                }
            }
            
            return found;
        }
        public bool IsValidSlotIndex(int slotIndex)
        {
            return ((slotIndex >= 0 && slotIndex < MaxSlotNumber) || (slotIndex >= 100 && slotIndex <= 106));
        }

        private void AddToItemList(int slotIndex, ItemInstance itemInstance, bool shouldNotifyQuest = false)
        {
            if (_itemList.ContainsKey(slotIndex) && _itemList[slotIndex].ItemId == itemInstance.ItemId)
            {
                var exists = _itemList[slotIndex];
                if (exists.StackCount + itemInstance.StackCount <= exists.Data.MaxStackSize)
                {
                    exists.StackCount += itemInstance.StackCount;
                    
                    OnInventoryChanged?.Invoke(slotIndex);

                    if (shouldNotifyQuest)
                    {
                        QuestNotify questNotify = new QuestNotify();
                        questNotify.ConditionType = EQuestConditionType.CollectItem;
                        questNotify.TargetId = itemInstance.ItemId;

                        for (int i = 0; i < itemInstance.StackCount; i++)
                        {
                            Managers.QuestManager.NotifyQuestEvent(questNotify);
                        }
                    }

                    return;
                }
            }
            
            itemInstance.SlotIndex = slotIndex;
            
            if (_itemList.TryAdd(slotIndex,itemInstance))
            {
                itemInstance.Owner = _ownerCharacter;
                OnInventoryChanged?.Invoke(slotIndex);

                if (shouldNotifyQuest)
                {
                    QuestNotify questNotify = new QuestNotify();
                    questNotify.ConditionType = EQuestConditionType.CollectItem;
                    questNotify.TargetId = itemInstance.ItemId;

                    for (int i = 0; i < itemInstance.StackCount; i++)
                    {
                        Managers.QuestManager.NotifyQuestEvent(questNotify);
                    }
                }
            }
        }

        private void RemoveFromItemList(int slotIndex)
        {
            if (_itemList.ContainsKey(slotIndex))
            {
                _itemList.Remove(slotIndex);
                OnInventoryChanged?.Invoke(slotIndex);
            }
        }
        
        public bool TryAddItem(ItemInstance itemInstance, bool isLoadingSaveFile = false)
        {
            if (itemInstance == null)
            {
                return false;
            }
            
            if (IsValidSlotIndex(itemInstance.SlotIndex))
            {
                if (_itemList.ContainsKey(itemInstance.SlotIndex))
                {
                    return false;
                }
                else
                {
                    AddToItemList(itemInstance.SlotIndex, itemInstance, !isLoadingSaveFile);
                    return true;
                }
            }
            else
            {
                int foundSlot = FindAvailableSlot(itemInstance);
                
                if (foundSlot > -1)
                {
                    AddToItemList(foundSlot, itemInstance, !isLoadingSaveFile);
                    return true;
                }
            }

            return false;
        }

        public void RemoveItem(int itemId, int amount)
        {
            //ToDo: Amount 깎기
            
            KeyValuePair<int, ItemInstance> found = _itemList.First((pair => pair.Value.ItemId == itemId));
            if (found.Value != null)
            {
                SetSlotEmpty(found.Value.SlotIndex);
            }
        }

        public List<ItemInstance> GetAllItemsMatchId(int itemId)
        {
            List<ItemInstance> ret = new List<ItemInstance>();
            
            foreach (ItemInstance instance in _itemList.Values)
            {
                if (instance.ItemId == itemId)
                {
                    ret.Add(instance);
                }
            }

            return ret;
        }
    }
}