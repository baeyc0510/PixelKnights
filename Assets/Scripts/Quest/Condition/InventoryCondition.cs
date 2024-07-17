using Inventory;
using Item;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryCondition : QuestClearCondition
{

    [SerializeField] private List<InvConditionObject> _invObjects;
    private Dictionary<EItemType, int> _conditionContainer = new();

    private InventoryComponent _playerInv;

    private void Start()
    {

        if (!_checkAble) return;

        _playerInv = Managers.Gameplay.GetPlayer().GetInventory();

        _playerInv.OnInventoryChanged += HandleInvChanged;

    }

    private void HandleInvChanged(int slotIndex)
    {

        if (!_checkAble) return;

        var t = _playerInv.GetItemInstanceInSlot(slotIndex).Data.ItemType;

        if (_conditionContainer.ContainsKey(t))
        {

            _conditionContainer[t]--;

        }

        CheckClear();

    }

    private void CheckClear()
    {

        bool b = false;

        foreach(var item in _conditionContainer.Values)
        {

            if(item != 0)
            {

                b = true;

            }

        }

        if (!b)
        {

            ClearQuest();

        }

    }

    private void OnDestroy()
    {
        
        _playerInv.OnInventoryChanged -= HandleInvChanged;

    }

    [System.Serializable]
    public class InvConditionObject
    {

        public EItemType itemType;
        public int targetCount;

    }

}
