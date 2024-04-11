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
        [SerializeField] private int _itemId;
        [SerializeField] private EItemType _itemType;
        [SerializeField] private string _itemName;
        [SerializeField] private Sprite _itemSprite;
        [SerializeField] private string _descriptionText;
        [SerializeField] private int _sellCost;
        [SerializeField] private int _maxStackSize;
        [SerializeField] private EffectData _itemEffect;
        public int ItemId { get { return _itemId;} }
        public EItemType ItemType{ get { return _itemType;}}
        public string ItemName { get { return _itemName;} }
        public Sprite ItemSprite { get { return _itemSprite; } }
        public string DescriptionText { get { return _descriptionText;} }
        public int SellCost { get { return _sellCost;} }
        public int MaxStackSize { get { return _maxStackSize;} }
        public EffectData ItemEffect { get { return _itemEffect;} }

        public ItemInstance CreateItemInstance(int stack = 1, int level = 0, SceneObject owner = null ,int slotIndex = -1)
        {
            ItemInstance instance = new ItemInstance();
            
            instance.Init(this);
            instance.StackCount = stack;
            instance.ItemLevel = level;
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