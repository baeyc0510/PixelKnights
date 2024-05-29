/*
* Class: QuestInstance
* Author: 최대원
* Created: 2024년 4월 14일 일요일
* Description: 퀘스트의 데이터
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class QuestInstance
{

    private float _questProgress;

    /// <summary>
    /// 퀘스트의 Id
    /// </summary>
    [field:SerializeField] public int QuestId { get; private set; }

    /// <summary>
    /// 퀘스트의 이름(중복 불가)
    /// </summary>
    [field:SerializeField] public string QuestName { get; private set; }

    /// <summary>
    /// 퀘스트의 설명
    /// </summary>
    [field:SerializeField, TextArea] public string QuestDescription { get; private set; }

    /// <summary>
    /// 퀘스트의 진행도
    /// </summary>
    public float QuestProgress
    {

        get
        {

            return _questProgress;

        }

        set
        {

            _questProgress = Mathf.Clamp(value, 0, QuestDataSO.MAX_QUEST_PROGRESS);

        }

    }

    /// <summary>
    /// 클리어 여부
    /// </summary>
    [HideInInspector] public bool IsClear = false;

}
