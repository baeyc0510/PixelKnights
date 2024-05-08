/*
* Class: RewardUI_Data
* Author: 최대원
* Created: 2024년 5월 08일 수요일
* Description: Data로 보상을 지급 할 때의 UI
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RewardUI_Data : UIElement
{

    [SerializeField] private TextElement _coinText;
    [SerializeField] private RewardUI_ItemSlot _slotPrefab;
    [SerializeField] private UIElement _slotParent;

    public void SetUpUI(RewardDataSO data)
    {

        foreach(var item in data.RewardDataList)
        {

            if(item.Type == ERewardType.Coin)
            {

                _coinText.Text = $"Gold : {item.Value}";

            }
            else
            {

                _slotParent
                    .CloneElement(_slotPrefab)
                    .SetUp(Managers.ItemManager.GetItemData(item.Value));

            }

        }

    }

}