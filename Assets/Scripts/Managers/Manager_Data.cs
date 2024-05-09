/*
 * Class: Manager_Data
 * Author: Yuchan Bae
 * Created: 2024년 4월 25일 목요일
 * Description: 게임 데이터 관리 매니저 (ItemData, QuestData, CharacterData, RewardData)
 */


using Item;
using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public class Manager_Data
{
    // ItemId,ItemData
    private Dictionary<int, ItemData> _itemDatas = new Dictionary<int, ItemData>();
    // QuestId,QuestData 
    private Dictionary<int, QuestData> _questDatas = new Dictionary<int, QuestData>();
    
        
    public void LoadAllData(Action<string, int, int> progress)
    {
        int loadCount = 0;
        int totalCount = 2; 
        
        LoadItemData(() => { loadCount++; progress.Invoke("Load Item Data", loadCount, totalCount);});
        LoadQuestData(() => { loadCount++; progress.Invoke("Load Quest Data",loadCount,totalCount);});
    }

    private void LoadItemData(Action onCompleted)
    {
        Managers.AssetManager.LoadAllAsync<ItemData>("Item", (key, count, totalCount) =>
        {
            ItemData loaded = Managers.AssetManager.GetLoadedAsset<ItemData>(key);
            ItemData data = Object.Instantiate(loaded);
            
            if (data != null)
            {
                _itemDatas.TryAdd(data.ItemId, data);
            }

            if (count == totalCount)
            {
                onCompleted.Invoke();
            }
            
            Debug.Log("Item "+data.ItemId+$" {count}/{totalCount}");
        });
    }

    private void LoadQuestData(Action onCompleted)
    {

        //디버그
        Managers.AssetManager.LoadAllAsync<QuestData>("Quest", (key, count, totalCount) =>
        {

            var data = Managers.AssetManager.GetLoadedAsset<QuestData>(key);
            _questDatas.Add(data.Data.QuestId, data);

            if (count == totalCount)
            {
                onCompleted.Invoke();
            }
            
            Debug.Log("Quset "+data.Data.QuestId+$" {count}/{totalCount}");
        });

    }

    public ItemData GetItemData(int itemId)
    {
        if (_itemDatas.TryGetValue(itemId, out ItemData found))
        {
            return found;
        }
        else
        {
            ItemData secondTry = Managers.ObjectManager.Instantiate<ItemData>($"Item_{itemId.ToString("D3")}");
            return secondTry;
        }
    }

    public QuestData GetQuestData(int questId)
    {
        if (_questDatas.TryGetValue(questId, out QuestData found))
        {
            return found;
        }
        else
        {
            QuestData secondTry = Managers.ObjectManager.Instantiate<QuestData>($"Quest_{questId.ToString("D3")}");
            return secondTry;
        }
    }
}
