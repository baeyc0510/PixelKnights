/*
 * Class: ItemTypes
 * Author: Yuchan Bae
 * Created: 2024년 4월 18일 목요일
 * Description: (Write DESCRIPTION)
 */

using AbilitySystem;
using AbilitySystem.Effect;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Item
{
    public enum EItemGroup
    {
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

    public struct ItemProperties
    {
        public int ItemId;
        public EItemType ItemType;
        public string ItemName;
        public Sprite ItemSprite;
        public string DescriptionText;
        public int SellCost;
        public int MaxStackSize;
        public List<EffectData> ItemEffects;
        public List<AbilityGrantInfo> AbilitiesToGrant;

   
    }

    [Serializable]
    public class MonsterDropTable
    {
        public List<MonsterDropData> Table;
    }
    
    [Serializable]
    public struct MonsterDropData
    {
        public int MonsterId;
        public ItemDropTable DropItemTable;
        public int DropGold;
    }
    
    public struct ItemDropTable
    {
        public List<ItemDropInfo> IndependentTrialDrops;
        public List<ItemDropInfo> SingleTrialDrops;

        public List<ItemData> GetDroppedItems()
        {
            List<ItemData> ret = new List<ItemData>();
            
            return ret;
        }
    }

    public enum EItemDropType
    {
        Independent,
        Single
    }
    
    public struct ItemDropInfo
    {
        public int ItemID;
        public EItemDropType DropType;
        public float DropRate;
    }
}