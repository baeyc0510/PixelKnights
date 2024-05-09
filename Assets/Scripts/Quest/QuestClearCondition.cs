/*
* Class: QuestClearCondition
* Author: 최대원
* Created: 2024년 5월 08일 수요일
* Description: 조건을 충족하면 자동으로 퀘스트가 클리어되도록 하는 클래스
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class QuestClearCondition : MonoBehaviour
{

    [SerializeField] private string _checkQuestName;

    protected bool _checkAble;

    protected virtual void Awake()
    {

        _checkAble = Managers.QuestManager.CheckClear(_checkQuestName) || !Managers.QuestManager.CheckReceive(_checkQuestName);

    }

    protected virtual void ClearQuest()
    {

        if (!_checkAble) return;

        _checkAble = false;

        Managers.QuestManager.SetProgress(_checkQuestName, 100);

    }

}
