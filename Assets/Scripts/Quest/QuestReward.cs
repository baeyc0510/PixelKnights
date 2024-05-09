/*
* Class: QuestReward
* Author: 최대원
* Created: 2024년 4월 14일
* Description: 퀘스트 보상 지급
*/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class QuestReward : ScriptableObject
{

    /// <summary>
    /// 퀘스트 보상 부여
    /// </summary>
    public abstract void GiveReward();

    /// <summary>
    /// 퀘스트 보상 지급 UI를 표현
    /// </summary>
    /// <param name="rootElement"></param>
    public abstract void SetRewardUI(UIElement rootElement);

}
