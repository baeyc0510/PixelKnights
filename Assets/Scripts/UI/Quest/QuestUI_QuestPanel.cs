/*
* Class: QuestUI_QuestPanel
* Author: 최대원
* Created: 2024년 4월 17일 수요일
* Description: 받거나 클리어한 퀘스트의 정보를 표현하는 UI
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuestUI_QuestPanel : UIElement
{

    private TextElement _questNameLable;
    private Quest _quest;

    protected override void Awake()
    {
        base.Awake();
        _questNameLable = FindElement<TextElement>();
    }

    public void SetQuestData(Quest quest)
    {

        _quest = quest;

        _questNameLable.Text = _quest.Data.QuestName;

    }

}
