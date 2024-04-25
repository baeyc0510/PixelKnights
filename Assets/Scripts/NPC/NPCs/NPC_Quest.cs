/*
* Class: NPC_Quest
* Author: 최대원
* Created: 2024년 4월 19일 금요일
* Description: 퀘스트를 주는 NPC
*/

using AbilitySystem.Ability;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPC_Quest : NPCBase
{

    //주는 퀘스트 이름, 나중에 여러 퀘스트도 받을 수 있도록 수정하기 
    [SerializeField] private List<string> _giveQuestContainer;

    /// <summary>
    /// 대화 데이터
    /// </summary>
    [SerializeField] private TalkDataSO _talkData;

    [SerializeField] private GameObject _questNotify;

    private string _currentQuestName;
    private bool _giveAble = true;

    private void Awake()
    {

        Managers.QuestManager.OnClearQuestChanged += SetUpNotify;
        Managers.QuestManager.OnReceiveQuestChanged += SetUpNotify;

        SetUpNotify();

    }

    public override void Interaction(Ability_Interaction interactionAbility)
    {

        if (_currentQuestName == string.Empty || !_giveAble)
        {

            interactionAbility.EndAbility();
            return;

        }

        StartCoroutine(Talking(interactionAbility));

    }

    private IEnumerator Talking(Ability_Interaction ablty)
    {

        yield return StartCoroutine(TalkSystem.Instance.StartTalking(_talkData));

        Managers.QuestManager.ReceiveQuest(_currentQuestName);

        ablty.EndAbility();

    }

    private void SetUpNotify()
    {

        CheckClearQuest();
        _questNotify.SetActive(!Managers.QuestManager.CheckClearOrRecv(_currentQuestName));

    }

    private void CheckClearQuest()
    {

        var q = Managers.QuestManager;

        foreach(var item in  _giveQuestContainer)
        {

            bool v = !q.CheckClearOrRecv(item);

            if (q.CheckReceive(item))
            {

                _currentQuestName = item;
                _giveAble = false;
                break;

            } 

            if (v)
            {

                _currentQuestName = item;
                _giveAble = true;
                break;

            }

        }

    }

    private void OnDestroy()
    {
        
        if(Managers.Destroyed) return;

        Managers.QuestManager.OnClearQuestChanged -= SetUpNotify;
        Managers.QuestManager.OnReceiveQuestChanged -= SetUpNotify;

    }

}
