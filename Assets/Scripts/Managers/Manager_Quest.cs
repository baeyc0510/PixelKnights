/*
 * Class: Manager_Quest
 * Author: Yuchan Bae
 * Created: 2024년 8월 14일 수요일
 * Description: (Write DESCRIPTION)
 */


using Inventory;
using Item;
using System.Collections.Generic;
using QuestSystem;
using System;

public class Manager_Quest
{
    private QuestStates _questStates = new QuestStates();

    public List<int> FinishedQuest => _questStates.FinishedQuests;
    public List<int> CompletedQuests => _questStates.CompletedQuests;
    public List<QuestInstance> WaitingQuests => _questStates.WaitingQuests;
    public List<QuestInstance> QuestsInProgress => _questStates.QuestsInProgress;

    private Dictionary<int, Action<int>> _onQuestCompletedCallbacks = new Dictionary<int, Action<int>>();
    private event Action _onQuestListUpdate;
    private event Action _onQuestProgressUpdate; 
    public event Action<int> _onUnlockQuest;
    public event Action<int> _onFinishQuest;

    public bool IsInProgress(int questId)
    {
        if (QuestsInProgress.FindIndex((instance => instance.Id == questId)) != -1)
        {
            return true;
        }

        return false;
    }

    public bool IsCompleted(int questId)
    {
        return CompletedQuests.Contains(questId);
    }

    public bool IsWaiting(int questId)
    {
        if (WaitingQuests.FindIndex((instance => instance.Id == questId)) != -1)
        {
            return true;
        }

        return false;
    }

    public bool IsFinished(int questId)
    {
        return FinishedQuest.Contains(questId);
    }

    public bool IsCompletedOrFinished(int questId)
    {
        return IsCompleted(questId) || IsFinished(questId);
    }

    public void GiveQuest(IQuestSystemInterface source, int questId)
    {
        QuestData questData = Managers.DataManager.GetQuestData(questId);
        if (questData != null)
        {
            if (IsInProgress(questId))
            {
                return;
            }
            
            QuestInstance questInstance = questData.CreateQuestInstance(source);
            _questStates.QuestsInProgress.Add(questInstance);
            OnUpdateQuestList();

            foreach (QuestProgress questProgress in questInstance.QuestProgresses)
            {
                if (questProgress.Condition.ConditionType == EQuestConditionType.CollectItem)
                {
                    InventoryComponent inventory = Managers.Gameplay.GetPlayer()?.GetInventory();

                    if (inventory != null)
                    {
                        List<ItemInstance> list = inventory.GetAllItemsMatchId(questProgress.Condition.TargetId);
                        foreach (var itemInstance in list)
                        {
                            questProgress.CurrentCount += itemInstance.StackCount;
                        }

                        if (list.Count > 0)
                        {
                            NotifyQuestEvent(new QuestNotify(EQuestConditionType.CollectItem,questProgress.Condition.TargetId));
                        }
                    }
                }
            }
        }
    }

    public void BindCallbackOnQuestListUpdate(Action callback)
    {
        _onQuestListUpdate -= callback;
        _onQuestListUpdate += callback;
    }
    public void BindCallbackOnQuestProgressUpdate(Action callback)
    {
        _onQuestProgressUpdate -= callback;
        _onQuestProgressUpdate += callback;
    }
    public void BindCallbackOnQuestUnlock(Action<int> callback)
    {
        _onUnlockQuest -= callback;
        _onUnlockQuest += callback;
    }
    
    public void BindCallbackOnQuestFinished(Action<int> callback)
    {
        _onFinishQuest -= callback;
        _onFinishQuest += callback;
    }
    
    public void BindCallbackOnSourceQuestCompleted(int sourceId, Action<int> callback)
    {
        if (_onQuestCompletedCallbacks.ContainsKey(sourceId))
        {
            _onQuestCompletedCallbacks[sourceId] -= callback;
            _onQuestCompletedCallbacks[sourceId] += callback;
        }
        else
        {
            _onQuestCompletedCallbacks[sourceId] = callback;
        }
    }

    public void NotifyQuestEvent(QuestNotify notify)
    {
        foreach (var questInstance in _questStates.QuestsInProgress)
        {
            if (questInstance.NotifyQuestEventAndCheck(notify))
            {
                OnUpdateQuestProgress();
            }
            
            if (questInstance.IsCompletedAll)
            {
                if (questInstance.Data.AutoCompleteWhenFulfill||Managers.DataManager.GetCharacterData(questInstance.QuestSourceId)==null)
                {
                    CompletedQuests.Add(questInstance.Id);
                }
                else
                {
                    WaitingQuests.Add(questInstance);
                }
                
                OnCompleteQuest(questInstance.QuestSourceId,questInstance.Id);
                
                foreach (int idToUnlock in questInstance.Data.UnlockIdsOnComplete)
                {
                    OnUnlockQuest(idToUnlock);
                }
            }
        }
        
        int completedCnt = _questStates.QuestsInProgress.RemoveAll(instance => instance.IsCompletedAll);
        if (completedCnt > 0)
        {
            OnUpdateQuestList();    
        }
    }

    public void CompleteWaitingQuest(int questId)
    {
        int removedCnt = WaitingQuests.RemoveAll((instance => instance.Id == questId));
        
        if (removedCnt > 0)
        {
            CompletedQuests.Add(questId);
            OnUpdateQuestList();
        }
    }

    /// <param name="questId">QuestId to finish</param>
    /// <returns>-1 = invalid access, 0 = failed give item, 1 = success</returns>
    public int TryFinishQuest(int questId)
    {
        QuestData questData = Managers.DataManager.GetQuestData(questId);
        if (questData == null)
        {
            return -1;
        }

        if (!CompletedQuests.Contains(questData.QuestId))
        {
            return -1;
        }

        if (questData.RewardItems.Count == 0 && questData.RewardGold == 0)
        {
            FinishQuest(questId);
            return 1;
        }

        if (TryGiveQuestReward(questData))
        {
            FinishQuest(questId);
            return 1;
        }
        else
        {
            return 0;
        }
    }

    private void FinishQuest(int questId)
    {
        int removed = _questStates.CompletedQuests.RemoveAll((id => id == questId));
        if (removed > 0)
        {
            _questStates.FinishedQuests.Add(questId);
            OnFinishQuest(questId);
            OnUpdateQuestList();
        }
    }
    
    private bool TryGiveQuestReward( QuestData questData)
    {
        if (questData == null)
        {
            return false;
        }

        if (!CompletedQuests.Contains(questData.QuestId) || FinishedQuest.Contains(questData.QuestId))
        {
            return false;
        }
            
        InventoryComponent inventory = Managers.Gameplay.GetPlayer()?.GetInventory();

        if (inventory != null)
        {
            List<QuestRewardItem> givenItems = new List<QuestRewardItem>();
            bool notEnoughSpace = false;
                
            foreach (var reward in questData.RewardItems)
            {
                ItemData itemData = Managers.DataManager.GetItemData(reward.ItemId);
                if (itemData == null)
                {
                    continue;
                }

                ItemInstance instance = itemData.CreateItemInstance(reward.Amount);
                if (inventory.TryAddItem(instance))
                {
                    givenItems.Add(reward);
                }
                else
                {
                    notEnoughSpace = true;
                    break;
                }
            }

            if (notEnoughSpace)
            {
                foreach (QuestRewardItem givenItem in givenItems)
                {
                    inventory.RemoveItem(givenItem.ItemId,givenItem.Amount);
                }

                return false;
            }

            inventory.Gold += questData.RewardGold;
            return true;
        }

        return false;
    }

    private void OnUpdateQuestList()
    {
        _onQuestListUpdate?.Invoke();
    }
    private void OnUpdateQuestProgress() {
        _onQuestProgressUpdate?.Invoke();
    }

    private void OnUnlockQuest(int questId)
    {
        _onUnlockQuest?.Invoke(questId);
    }
    
    private void OnCompleteQuest(int sourceId, int questId)
    {
        if (_onQuestCompletedCallbacks.ContainsKey(sourceId))
        {
            _onQuestCompletedCallbacks[sourceId]?.Invoke(questId);
        }
    }

    private void OnFinishQuest(int questId)
    {
        _onFinishQuest?.Invoke(questId);
    }
}