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

    public const float MAX_QUEST_PROGRESS = 100f;

    [field: SerializeField] public QuestData Data { get; private set; }
    [field: SerializeField] public QuestReward Reward { get; private set; }

    /// <summary>
    /// 퀘스트 클리어 처리
    /// </summary>
    /// <returns>클리어 처리 성공 여부</returns>
    public bool QuestClear()
    {

        if (Data.QuestProgress < MAX_QUEST_PROGRESS) return false;

        if(Reward != null)
        {

            Reward.GiveReward();

        }

        Data.IsClear = true;

        return true;

    }

    /// <summary>
    /// 진척도 추가
    /// </summary>
    /// <param name="value">추가할 값</param>
    public void AddProgress(float value)
    {

        Data.QuestProgress += value;

    }


    /// <summary>
    /// 진척도 설정
    /// </summary>
    /// <param name="value">설정할 값</param>
    public void SetProgress(float value)
    {

        Data.QuestProgress = value;

    }

}
