/*
 * Class: Quest
 * Author: 최대원
 * Created: 2024년 4월 14일 일요일
 * Description: 퀘스트
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "SO/Quest")]
public class QuestDataSO : ScriptableObject
{

    public const float MAX_QUEST_PROGRESS = 100f;

    [field: SerializeField] public QuestInstance Data { get; private set; }
    [field: SerializeField] public QuestReward Reward { get; private set; }
    [field: SerializeField] public bool ImmediateClear { get; private set; }

    /// <summary>
    /// 퀘스트 클리어 처리
    /// </summary>
    /// <returns>성공 여부</returns>
    public bool QuestClear()
    {

        if (!ImmediateClear)
        {

            if (Data.QuestProgress < MAX_QUEST_PROGRESS) return false;

        }


        if(Reward != null)
        {

            Reward.GiveReward();

        }

        Data.IsClear = true;

        return true;

    }

    /// <summary>
    /// 진척도 더하기
    /// </summary>
    /// <param name="value">더할 값</param>
    public void AddProgress(float value)
    {

        Data.QuestProgress += value;

    }


    /// <summary>
    /// 진척도 설정하기
    /// </summary>
    /// <param name="value">설정할 값</param>
    public void SetProgress(float value)
    {

        Data.QuestProgress = value;

    }

}
