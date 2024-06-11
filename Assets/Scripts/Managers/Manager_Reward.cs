/*
* Class: Manager_Reward
* Author: 최대원
* Created: 2024년 5월 08일 수요일
* Description: 보상 데이터를 관리하는 매니져
*/

using Inventory;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Manager_Reward
{

    private Dictionary<int, RewardDataSO> _rewardDataContainer = new();

    /// <summary>
    /// ID를 통하여 RewardData를 찾아오기
    /// </summary>
    /// <param name="id">ID</param>
    /// <returns>RewardData</returns>
    public RewardDataSO GetRewardData(int id)
    {

        if(!_rewardDataContainer.TryGetValue(id, out var value))
        {

            value = Managers.AssetManager.GetLoadedAsset<RewardDataSO>($"Reward_{id}");

            if(value != null)
            {

                _rewardDataContainer.Add(id, value);

            }

        }

        return value;

    }

    /// <summary>
    /// 보상을 지급
    /// </summary>
    /// <param name="id">ID</param>
    /// <param name="inv">지급 할 인벤토리</param>
    public void GiveReward(int id, InventoryComponent inv)
    {

        var data = GetRewardData(id);

        GiveReward(data, inv);

    }

    /// <summary>
    /// 보상을 지급
    /// </summary>
    /// <param name="data">아이템의 데이터</param>
    /// <param name="inv">지급 할 인벤토리</param>
    public void GiveReward(RewardDataSO data, InventoryComponent inv)
    {

        if(data != null)
        {

            foreach(var item in data.RewardDataList)
            {

                if(item.Type == ERewardType.Coin)
                {

                    inv.Gold += item.Value;

                }
                else
                {

                    var itemData = Managers.DataManager.GetItemData(item.Value);
                    inv.TryAddItem(itemData.CreateItemInstance());

                }

            }

            if(data.EndTalk != null)
            {

                Managers.Gameplay.StartCorutione(TalkSystem.Instance.StartTalking(data.EndTalk));

            }

        }

    }

}
