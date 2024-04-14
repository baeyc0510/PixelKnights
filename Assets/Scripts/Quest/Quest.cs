/*
 * Class: Quest
 * Author: 최대원
 * Created: 2024년 4월 14일 일요일
 * Description: 기본적인 퀘스트
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Quest : ScriptableObject
{

    [field: SerializeField] public QuestData Data { get; private set; }
    [field: SerializeField] public QuestReward Reward { get; private set; }

    /// <summary>
    /// 퀘스트 클리어시 호출
    /// </summary>
    public void QuestClear()
    {

        if(Reward != null)
        {

            Reward.GiveReward();

        }

    }

}
