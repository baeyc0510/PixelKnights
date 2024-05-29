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

[CreateAssetMenu(menuName = "Contents/Reward/Data")]
public class Reward_RewardData : QuestReward
{

    [SerializeField] private int _rewardDataID;
    [SerializeField] private RewardUI_Data _uiPrefab;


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

        rootElement.Clear();

        var elem = rootElement.CloneElement(_uiPrefab);
        elem.SetUpUI(Managers.RewardManager.GetRewardData(_rewardDataID));
        elem.transform.localPosition = Vector3.zero;


    }

}
