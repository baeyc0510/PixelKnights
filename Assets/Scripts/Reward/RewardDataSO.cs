/*
* Class: RewardDataSO
* Author: 최대원
* Created: 2024년 5월 07일 화요일
* Description: 보상 데이터 테이블
*/

using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// 보상 데이터 구조체
/// </summary>
[System.Serializable]
public struct RewardData
{

    public float Percentage;
    public ERewardType Type;
    public int Value;

}

/// <summary>
/// 보상 타입
/// </summary>
public enum ERewardType
{

    Item,
    Coin

}

public class RewardDataSO : ScriptableObject
{
    
    [field:SerializeField] public int RewardDataID { get; private set; }
    [field:SerializeField] public List<RewardData> RewardDataList { get; private set; }
    [field:SerializeField] public TalkDataSO EndTalk { get; private set; }

    public void SetUpData(int rewardDataID, List<RewardData> rewardDataList)
    {

        RewardDataID = rewardDataID;
        RewardDataList = rewardDataList.ToList(); //복사하기

    }

}