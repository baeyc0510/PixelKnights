/*
 * Class: Manager_Data
 * Author: Yuchan Bae
 * Created: 2024년 4월 25일 목요일
 * Description: 게임 데이터 관리 매니저 (ItemData, QuestData, CharacterData, RewardData)
 */


using Item;
using System;
using System.Collections.Generic;

public class Manager_Data
{
    // ItemId,ItemData
    private Dictionary<int, ItemData> _itemDatas = new Dictionary<int, ItemData>();
    // QuestId,QuestData 
    private Dictionary<int, Quest> _questDatas = new Dictionary<int, Quest>();
    
        
    public void LoadAllData(Action<string, int, int> progress)
    {
        int loadCount = 0;
        int totalCount = 4; 
        
        LoadItemData(() => { loadCount++; progress.Invoke("Load Item Data", loadCount, totalCount);});
        LoadQuestData(() => { loadCount++; progress.Invoke("Load Quest Data",loadCount,totalCount);});
    }

    private void LoadItemData(Action onCompleted)
    {
        
    }

    private void LoadQuestData(Action onCompleted)
    {
        //temp
        int qId = 0;
        
        Managers.AssetManager.LoadAllAsync<Quest>("Quest", (key, count, totalCount) =>
        {
            Quest loaded = Managers.AssetManager.GetLoadedAsset<Quest>(key);
            if (loaded != null)
            {
                _questDatas.TryAdd(qId++, loaded);
            }

            if (count == totalCount)
            {
                onCompleted.Invoke();
            }
        });
    }

    public ItemData GetItemData(int itemId)
    {
        if (_itemDatas.TryGetValue(itemId, out ItemData found))
        {
            return found;
        }

        return null;
    }

    public Quest GetQuestData(int questId)
    {
        if (_questDatas.TryGetValue(questId, out Quest found))
        {
            return found;
        }

        return null;
    }
}
