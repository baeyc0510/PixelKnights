/*
 * Class: ItemData
 * Author: Yuchan Bae
 * Created: 오후 5:48:06
 * Description: (Write DESCRIPTION)
 */

using AbilitySystem.Effect;
using UnityEngine;

namespace Item
{
    public enum EItemType
    {
        None,
    }
    [CreateAssetMenu(fileName = "ItemData", menuName = "Contents/Item", order = 0)]
    public class ItemData : ScriptableObject
    {
        [SerializeField]
        public int ItemId{get; private set;}
        [SerializeField]
        public EItemType ItemType{get; private set;}
        [SerializeField]
        public string ItemName { get; private set; }
        [SerializeField]
        public Sprite ItemSprite{get; private set;}
        [SerializeField]
        public string DescriptionText{get; private set;}
        [SerializeField]
        public int SellCost{get; private set;}
        [SerializeField]
        public int MaxStackSize{get; private set;}
        [SerializeField]
        public EffectData ItemEffect{get; private set;}

        public ItemInstance CreateItemInstance(int stack = 1, int level = 0, int slotIndex = -1)
        {
            ItemInstance instance = new ItemInstance();
            
            instance.Init(this);
            instance.StackCount = stack;
            instance.SlotIndex = slotIndex;
            
            return instance;
        }
    }

    public class ItemSaveData
    {
        public int ItemId;
        public int ItemLevel;
        public int StackCount;
        public int SlotIndex;
    }
}