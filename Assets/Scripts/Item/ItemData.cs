/*
 * Class: ItemData
 * Author: Yuchan Bae
 * Created: 2024년 4월 18일 목요일
 * Description: 아이템 정의 ScriptalbeObject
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
        [SerializeField] private int _itemId;
        [SerializeField] private EItemType _itemType;
        [SerializeField] private string _itemName;
        [SerializeField] private Sprite _itemSprite;
        [SerializeField] private string _descriptionText;
        [SerializeField] private int _sellCost;
        [SerializeField] private int _maxStackSize;
        [SerializeField] private List<EffectData> _itemEffects = new List<EffectData>();
        [SerializeField] private List<AbilityGrantInfo> _abilitiesToGrant = new List<AbilityGrantInfo>();
        [SerializeField] private List<int> _sellItem = new(); //아이템을 구매하기 위하여 필요한 아이템의 코드
        [SerializeField] private int _maxBuyCount;

        public int ItemId { get { return _itemId;} }
        public EItemType ItemType{ get { return _itemType;}}
        public string ItemName { get { return _itemName;} }
        public Sprite ItemSprite { get { return _itemSprite; } }
        public string DescriptionText { get { return _descriptionText;} }
        public int SellCost { get { return _sellCost;} }
        public int MaxStackSize { get { return _maxStackSize;} }
        public List<EffectData> ItemEffects { get { return _itemEffects;} }
        public List<AbilityGrantInfo> AbilitiesToGrant { get { return _abilitiesToGrant; } }

        public List<int> SellItem => _sellItem;
        public int MaxBuyCount => _maxBuyCount;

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

        public void SetItemData(string[] data)
        {

            _itemId = int.Parse(data[0]);
            _itemType = GetItemType(data[1]);
            _itemName = data[2];
            _descriptionText = data[3];

            var costData = data[4].Replace("₩", "");
            costData = costData.Replace(",", "");

            _sellCost = int.Parse(costData);

            var len = data[5].Split(',');

            foreach(var item in len)
            {

                _sellItem.Add(int.Parse(item));

            }

            _maxStackSize = int.Parse(data[6]);
            _maxBuyCount = int.Parse(data[7]);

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