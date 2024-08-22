/*
 * Class: ItemTypes
 * Author: Yuchan Bae
 * Created: 2024년 4월 18일 목요일
 * Description: (Write DESCRIPTION)
 */

using AbilitySystem;
using AbilitySystem.Effect;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Item
{
    public enum EItemGroup
    {
        None,
        Equipment,
        Consumable,
        Quest,
        Miscellaneous
    }
    public enum EItemType
    {
        None,
        Weapon,
        Armor_Head,
        Armor_Top,
        Armor_Shoes,
        ForceArtifact,
        ProtectionArtifact,
        VigorArtifact,
        Consumable,
    }

    [System.Serializable]
    public class ItemDropRate
    {
        public int ItemId;
        public float DropRate;
        public int DropAmount = 1;
    }

    public class ItemDrop
    {
        private int _itemId;
        private int _dropAmount;

        public int ItemId => _itemId;
        public int DropAmount => _dropAmount;

        public ItemDrop(int id, int amount)
        {
            _itemId = id;
            _dropAmount = amount;
        }
    }
    
    [System.Serializable]
    public class ItemDropTableData
    {
        public int TableId;
        public string TableName;
        public bool IndependentTrials = true;
        public List<ItemDropRate> ItemDropRates = new List<ItemDropRate>();
        
        public List<ItemDrop> GetDroppedItems()
        {
            List<ItemDrop> droppedItems = new List<ItemDrop>();

            if (IndependentTrials)
            {
                foreach (var itemDropRate in ItemDropRates)
                {
                    if (UnityEngine.Random.Range(0f, 100f) < itemDropRate.DropRate)
                    {
                        droppedItems.Add(new ItemDrop(itemDropRate.ItemId,itemDropRate.DropAmount) );
                    }
                }
            }
            else
            {
                float totalDropRate = ItemDropRates.Sum(item => item.DropRate);
                totalDropRate = Mathf.Max(totalDropRate, 100.0f);

                float roll = UnityEngine.Random.Range(0f, totalDropRate);
                float cumulative = 0f;

                foreach (var itemDropRate in ItemDropRates)
                {
                    cumulative += itemDropRate.DropRate;
                    if (roll < cumulative)
                    {
                        droppedItems.Add(new ItemDrop(itemDropRate.ItemId, itemDropRate.DropAmount));
                        break; // 한 개만 드랍되므로 루프 종료
                    }
                }
            }

            return droppedItems;
        }
    }
}