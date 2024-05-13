/*
* Class: QuestUI_RecvQuestUI
* Author: 최대원
* Created: 2024년 4월 18일 목요일
* Description: 받은 퀘스트들을 보여주는UI
*/

using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QuestUI_RecvQuestUI : UIElement
{

    /// <summary>
    /// 퀘스트 패널들의 부모
    /// </summary>
    [SerializeField] private UIElement _questPanelRoot;

    /// <summary>
    /// 드롭다운 패널
    /// </summary>
    [SerializeField] private UIElement _dropDownPanel;

    /// <summary>
    /// 퀘스트 패널의 프리팹
    /// </summary>
    [SerializeField] private QuestUI_QuestPanel _questPanelPrefab; //나중에 어드래서블로 교환

    /// <summary>
    /// 최소 패널 크기
    /// </summary>
    [SerializeField] private float _minPanelSize;

    /// <summary>
    /// 최대 패널 크기
    /// </summary>
    [SerializeField] private float _maxPanelSize;

    [SerializeField] private Image _dropDownBarUI;
    [SerializeField] private Sprite _openSprite, _closeSprite;

    /// <summary>
    /// 패널이 열려있는가
    /// </summary>
    private bool _isPanelOpen;

    /// <summary>
    /// 퀘스트 패널을 클릭하였을 때
    /// </summary>
    public event Action<QuestDataSO> OnQuestPanelClick;

    private void OnEnable()
    {

        Managers.QuestManager.OnReceiveQuestChanged += HandleQuestChanged;
        Managers.QuestManager.OnClearQuestChanged += HandleQuestChanged;

        
        HandleQuestChanged();

    }

    /// <summary>
    /// 퀘스트를 수주하거나 클리어 하였을 때
    /// </summary>
    private void HandleQuestChanged()
    {

        _questPanelRoot.Clear();

        var quests = Managers.QuestManager.GetReceiveQuest();

        foreach(var item in  quests)
        {

            var panel = _questPanelRoot.CloneElement(_questPanelPrefab);
            panel.SetUpData(item, HandlePanelClick);

        }

    }

    private void HandlePanelClick(QuestDataSO quest)
    {

        OnQuestPanelClick?.Invoke(quest);

    }

    /// <summary>
    /// 드롭다운 패널을 열거나 닫는다
    /// </summary>
    public void OpenOrClosePanel()
    {

        if (_isPanelOpen)
        {

            _dropDownBarUI.sprite = _closeSprite;

        }
        else
        {

            _dropDownBarUI.sprite = _openSprite;

        }

        var cnt = Managers.QuestManager.GetReceiveQuest().Count;

        var hig = _isPanelOpen ? 0 : Mathf.Clamp(_maxPanelSize, _maxPanelSize, cnt * 100);
        var wid = _dropDownPanel.RTTransform.sizeDelta.x;

        DOTween.To(
            () => _dropDownPanel.RTTransform.sizeDelta,
            x => _dropDownPanel.RTTransform.sizeDelta = x,
            new Vector2(wid, hig), 
            0.2f)
            .SetEase(Ease.OutQuad);

        _isPanelOpen = !_isPanelOpen;

    }

    private void OnDisable()
    {

        if (Managers.Destroyed) return;

        Managers.QuestManager.OnReceiveQuestChanged -= HandleQuestChanged;
        Managers.QuestManager.OnClearQuestChanged -= HandleQuestChanged;

    }

}