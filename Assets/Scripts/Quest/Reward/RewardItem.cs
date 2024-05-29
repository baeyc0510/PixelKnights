using Inventory;
using Item;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Contents/Reward/Item")]
public class RewardItem : QuestReward
{

    [SerializeField] private List<ItemData> _rewardTable;
    [SerializeField] private RewardUI_Item _prefab;

    public override void GiveReward()
    {
        foreach (ItemData item in _rewardTable)
        {

            FindObjectOfType<InventoryComponent>().TryAddItem(item.CreateItemInstance());

        }
    }

    public override void SetRewardUI(UIElement rootElement)
    {

        rootElement.Clear();

        var clone = rootElement.CloneElement(_prefab);
        clone.SetUpUI(_rewardTable);
        clone.transform.localPosition = Vector3.zero;

    }

}
