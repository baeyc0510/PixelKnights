/*
* Class: MouseHoverEventComponent
* Author: 최대원
* Created: 2024년 6월 02일 일요일
* Description: 엄청난 클래스
*/

using System;
using System.Collections;
using System.Collections.Generic;
using UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class MouseHoverEventComponent : UIElementComponent
{

    [SerializeField] private UnityEvent _enterEvent;
    [SerializeField] private UnityEvent _exitEvent;

    protected override void Awake()
    {
        base.Awake();
        
        UI_EventHandler.BindEvent(gameObject,HandleEnter,EUIEventType.PointerEnter);
        UI_EventHandler.BindEvent(gameObject,HandleExit,EUIEventType.PointerExit);
    }

    protected virtual void HandleEnter(PointerEventData evt)
    {
        _enterEvent?.Invoke();
    }

    protected virtual void HandleExit(PointerEventData evt)
    {
        _exitEvent?.Invoke();
    }
}
