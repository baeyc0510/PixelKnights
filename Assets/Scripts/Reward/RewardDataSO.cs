/*
* Class: RewardDataSO
* Author: 최대원
* Created: 2024년 5월 07일 화요일
* Description: 보상 데이터 테이블
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 보상 데이터 구조체
/// </summary>
public struct RewardData
{

    public RewardType Type;
    public float Percentage;

}

/// <summary>
/// 보상 타입
/// </summary>
public enum RewardType
{

    Item,
    Coin

}

public class RewardDataSO : ScriptableObject
{
    
    public int RewardDataID { get; private set; }

}
