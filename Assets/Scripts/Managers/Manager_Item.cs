/*
* Class: Manager_Item
* Author: 최대원
* Created: 2024년 5월 07일 수요일
* Description: 아이템 데이터를 관리하는 메니저
*/

using Item;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Manager_Item
{

    private Dictionary<int, ItemData> _itemContainer = new();

    public void Init()
    {

        Managers.AssetManager.LoadAllAsync<ItemData>("Item", HandleLoaded);

    }

    private void HandleLoaded(string key, int arg2, int arg3)
    {

        var data = Managers.AssetManager.GetLoadedAsset<ItemData>(key);

        _itemContainer.Add(data.ItemId, data);

    }

    /// <summary>
    /// 아이템 데이터를 가져온다
    /// </summary>
    /// <param name="id">Id</param>
    /// <returns>ItemData</returns>
    public ItemData GetItemData(int id)
    {

        return _itemContainer[id];

    }

}