/*
 * Class: NPC_Quest
 * Author: 최대원
 * Created: 2024년 4월 19일 금요일
 * Description: 퀘스트를 주는 NPC
 */

using AbilitySystem;
using AbilitySystem.Ability;
using Event;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Utils;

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

    public override void Interact(SceneObject target)
    {
        if (_currentQuestName == string.Empty || !_giveAble)
        {
            EndInteraction(target);
            return;
        }

        StartCoroutine(Talking(target));
    }

    private IEnumerator Talking(SceneObject target)
    {
        yield return StartCoroutine(TalkSystem.Instance.StartTalking(_talkData));

        Managers.QuestManager.ReceiveQuest(_currentQuestName);
        
        EndInteraction(target);
    }

    protected void EndInteraction(SceneObject target)
    {
        // GameplayLibrary.EndInteraction(target);
        
        // // 방법 1 : CancelAbility사용
        // if (target is IAbilitySystemInterface ASI)
        // {
        //     ASI.GetAbilitySystemComponent().CancelAbilityByTag(EGameplayTag.Ability_Interaction);
        // }
        
        // 방법 2 : 이벤트 방식
        if (target is IAbilitySystemInterface ASI)
        {
            ASI.GetAbilitySystemComponent()?.NotifyEvent(EEventNames.EndInteraction); 
        }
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
