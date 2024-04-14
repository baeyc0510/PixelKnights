/*
* Class: QuestReward
* Author: 최대원
* Created: 2024년 4월 14일 일요일
* Description: 퀘스트의 보상 지급 관리
*/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class QuestReward : ScriptableObject
{

    /// <summary>
    /// 퀘스트 클리어시 보상을 지급하는 메서드
    /// </summary>
    public abstract void GiveReward();

}
