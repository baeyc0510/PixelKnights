/*
* Class: ButtonElement
* Author: 최대원
* Created: 2024년 4월 17일 수요일
* Description: 버튼기능을 하는 UI요소
*/

using System;
using System.Collections;
using System.Collections.Generic;
using UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using Utils;

public class ButtonElement : ImageElement
{

    /// <summary>
    /// 클릭 시 이밴트
    /// </summary>
    [SerializeField] private UnityEvent _clickEvent;
    
    
    public TextElement ButtonText { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        
        ButtonText =  FindElement<TextElement>();
        UI_EventHandler.BindEvent(gameObject,HandleMouseDown,EUIEventType.PointerDown);
    }

    private void HandleMouseDown(PointerEventData evt)
    {
        PointerEventData.InputButton inputBtn = evt.button;
        
        if(inputBtn == PointerEventData.InputButton.Left)
        {

            _clickEvent?.Invoke();

        }

    }

    public void BindClickEvent(UnityAction onClickAction)
    {
        _clickEvent.AddListener(onClickAction);
    }

    
}