/*
* Class: QuestUI_QuestDataPanel
* Author: 최대원
* Created: 2024년 4월 18일 목요일
* Description: 퀘스트 창 UI
*/

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuestUI_QuestDataPanel : UIElement
{

    /// <summary>
    /// 퀘스트 이름 텍스트
    /// </summary>
    [SerializeField] private TextElement _questNameText;

    /// <summary>
    /// 퀘스트 설명 텍스트
    /// </summary>
    [SerializeField] private TextElement _questDescText;

    /// <summary>
    /// 자식 패널
    /// </summary>
    [SerializeField] private UIElement _panel;

    /// <summary>
    /// 자식 패널
    /// </summary>
    [SerializeField] private UIElement _rewardPanel;

    /// <summary>
    /// 받은 퀘스트UI
    /// </summary>
    [SerializeField] private QuestUI_RecvQuestUI _recvQuestUI;

    /// <summary>
    /// 현재 표시중인 퀘스트
    /// </summary>
    private QuestDataSO _quest;

    protected override void Awake()
    {

        base.Awake();

        _recvQuestUI.OnQuestPanelClick += HandleQuestPanelClick;

    }

    /// <summary>
    /// 퀘스트 패널이 클릭 되었을 때
    /// </summary>
    /// <param name="quest"></param>
    private void HandleQuestPanelClick(QuestDataSO quest)
    {

        _quest = quest;

        _panel.gameObject.SetActive(true);

        _questNameText.Text = quest.Data.QuestName;
        _questDescText.Text = quest.Data.QuestDescription;

        _quest.Reward.SetRewardUI(_rewardPanel);

    }

    public void ClearQuest()
    {

        if (Managers.QuestManager.ClearQuest(_quest.Data.QuestId))
        {

            _panel.gameObject.SetActive(false);
            _quest = null;

        }

    }

}