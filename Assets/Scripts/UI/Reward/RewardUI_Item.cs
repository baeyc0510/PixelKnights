using Item;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RewardUI_Item : UIElement
{

    [SerializeField] private RewardUI_ItemSlot _prefab;

    public void SetUpUI(List<ItemData> data)
    {

        foreach(var item in data)
        {

            CloneElement(_prefab).SetUp(item);

        }

    }

}