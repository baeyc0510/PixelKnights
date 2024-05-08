/*
* Class: Reward_RewardData
* Author: 최대원
* Created: 2024년 5월 08일 수요일
* Description: RewardData를 이용한 보상 지급방법
*/

using Inventory;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Reward_RewardData : QuestReward
{

    [SerializeField] private int _rewardDataID;


    public override void GiveReward()
    {

        var compo = FindObjectOfType<InventoryComponent>();

        if(compo != null)
        {


            Managers.RewardManager.GiveReward(_rewardDataID, compo);

        }


    }

    public override void SetRewardUI(UIElement rootElement)
    {



    }

}
