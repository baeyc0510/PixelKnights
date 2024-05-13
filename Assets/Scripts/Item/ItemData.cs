/*
 * Class: ItemData
 * Author: Yuchan Bae
 * Created: 오후 5:48:06
 * Description: (Write DESCRIPTION)
 */

using System.Collections.Generic;
using AbilitySystem;
using AbilitySystem.Effect;
using UnityEngine;

namespace Item
{
    
    [CreateAssetMenu(fileName = "ItemData", menuName = "Contents/Item", order = 0)]
    public class ItemData : ScriptableObject
    {
        [SerializeField] private ItemProperties _properties;

        public int ItemId { get { return _properties.ItemId;} }
        public EItemType ItemType{ get { return _properties.ItemType;}}
        public string ItemName { get { return _properties.ItemName;} }
        public Sprite ItemSprite { get { return _properties.ItemSprite; } }
        public string DescriptionText { get { return _properties.DescriptionText;} }
        public int SellCost { get { return _properties.SellCost;} }
        public int MaxStackSize { get { return _properties.MaxStackSize;} }
        public List<EffectData> ItemEffects { get { return _properties.ItemEffects;} }
        public List<AbilityGrantInfo> AbilitiesToGrant { get { return _properties.AbilitiesToGrant; } }
        
        public ItemInstance CreateItemInstance(int stack = 1, int level = 0, SceneObject owner = null ,int slotIndex = -1)
        {
            EItemGroup itemGroup = GetItemGroup();
            ItemInstance instance = null;
            
            if (itemGroup == EItemGroup.Equipment)
            {
                instance = new EquipmentItemInstance();
            }
            else
            {
                instance = new ItemInstance();
            }
            
            instance.Init(this);
            instance.StackCount = stack;
            instance.ItemLevel = level;
            instance.SlotIndex = slotIndex;
            
            return instance;
        }

        public EItemGroup GetItemGroup()
        {
            return GetItemGroup(ItemType);
        }

        public static EItemGroup GetItemGroup(EItemType itemType)
        {
            EItemGroup ret;
            switch (itemType)
            {
                case EItemType.Weapon :
                case EItemType.Armor_Head :
                case EItemType.Armor_Top :
                case EItemType.Armor_Shoes :
                case EItemType.ForceArtifact :
                case EItemType.ProtectionArtifact :
                case EItemType.VigorArtifact :
                    ret = EItemGroup.Equipment;
                    break;
                case EItemType.Consumable :
                    ret = EItemGroup.Consumable;
                    break;
                default:
                    ret = EItemGroup.Miscellaneous;
                    break;
            }

            return ret;
        }

        private EItemType GetItemType(string type)
        {

            return type switch
            {

                "무기" => EItemType.Weapon,
                "방어구 머리" => EItemType.Armor_Head,
                "방어구 상의" => EItemType.Armor_Top,
                "방어구 신발" => EItemType.Armor_Shoes,
                "힘의 유물" => EItemType.ForceArtifact,
                "수호의 유물" => EItemType.ProtectionArtifact,
                "활력의 유물" => EItemType.VigorArtifact,
                "소비 아이템" => EItemType.Consumable,
                _ => EItemType.None

            };

        }
        
        public void SetItemProperties(ItemProperties props)
        {
            _properties = props;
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

