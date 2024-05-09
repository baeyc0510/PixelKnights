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
    private Dictionary<int, QuestData> _questDatas = new Dictionary<int, QuestData>();
    
        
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

        //디버그
        Managers.AssetManager.LoadAllAsync<QuestData>("Quest", (key, _, _) =>
        {

            var data = Managers.AssetManager.GetLoadedAsset<QuestData>(key);
            _questDatas.Add(data.Data.QuestId, data);

            onCompleted?.Invoke();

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

    public QuestData GetQuestData(int questId)
    {
        if (_questDatas.TryGetValue(questId, out QuestData found))
        {
            return found;
        }

        return null;
    }
}
