/*
* Class: QuestUI_QuestPanel
* Author: 최대원
* Created: 2024년 4월 18일 목요일
* Description: 받은 퀘스트 정보 UI
*/

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class QuestUI_QuestPanel : UIElement
{

    private TextElement _questText;
    // private QuestDataSO _quest;
    // private Action<QuestDataSO> _buttonClicked;

    protected override void Awake()
    {

        base.Awake();

        _questText = FindElement<TextElement>();

        // OnMouseDown += HandleMouseDown;

    }

    // private void HandleMouseDown(PointerEventData.InputButton inputBtn)
    // {
    //
    //     if(inputBtn == PointerEventData.InputButton.Left && _quest != null)
    //     {
    //
    //         _buttonClicked?.Invoke(_quest);
    //
    //     }
    //
    // }
    //
    // /// <summary>
    // /// 패널의 데이터를 설정
    // /// </summary>
    // /// <param name="quest">설정 할 퀘스트</param>
    // /// <param name="panelClickCallback">클릭시 실행할 이밴트</param>
    // public void SetUpData(QuestDataSO quest, Action<QuestDataSO> panelClickCallback)
    // {
    //
    //     _buttonClicked = panelClickCallback;
    //     _quest = quest;
    //     _questText.Text = quest.Data.QuestName;
    //
    // }

}
