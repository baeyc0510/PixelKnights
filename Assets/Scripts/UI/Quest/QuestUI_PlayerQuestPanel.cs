/*
* Class: QuestUI_PlayerQuestPanel
* Author: 최대원
* Created: 2024년 4월 17일 화요일
* Description: 플레이어가 받은 퀘스트 정보, 클리어 한 퀘스트 정보를 표현하는 UI
*/

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuestUI_PlayerQuestPanel : UIElement
{

    [SerializeField] private UIElement _questPanelRoot;
    [SerializeField] private QuestUI_QuestPanel _questPanelPrefab; //나중에 어드레서블로 바꾸기
    
    /// <summary>
    /// 현재 어떤 퀘스트를 보여주고 있는가
    /// </summary>
    private EPanelState _currentState;

    public enum EPanelState
    {

        Recv,
        Clear,

    }

    private void OnEnable()
    {

        Managers.QuestManager.OnClearQuestChanged += HandleQuestChange;
        Managers.QuestManager.OnReceiveQuestChanged += HandleQuestChange;

        SettingPanel(EPanelState.Recv);

    }


    /// <summary>
    /// 퀘스트 패널을 생성
    /// </summary>
    /// <param name="panelState"></param>
    private void SettingPanel(EPanelState panelState)
    {

        _questPanelRoot.Clear();

        var questDatas = panelState == EPanelState.Clear ? Managers.QuestManager.GetClearQuest() : Managers.QuestManager.GetReceiveQuest();

        foreach(var item in questDatas)
        {

            //수정
            _questPanelRoot.CloneElement(_questPanelPrefab).SetUpPanel(item, null);

        }

        _currentState = panelState;

    }

    private void HandleQuestChange()
    {

        SettingPanel(_currentState);

    }

    /// <summary>
    /// 퀘스트 패널 설정(UnityEvent와 연동용)
    /// </summary>
    /// <param name="state"></param>
    public void SettingPanel(int state)
    {

        SettingPanel((EPanelState)state);

    }

    private void OnDisable()
    {

        if (Managers.Destroyed == true) return;

        Managers.QuestManager.OnClearQuestChanged -= HandleQuestChange;
        Managers.QuestManager.OnReceiveQuestChanged -= HandleQuestChange;

    }

}