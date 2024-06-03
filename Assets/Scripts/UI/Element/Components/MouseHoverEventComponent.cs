/*
* Class: MouseHoverEventComponent
* Author: 최대원
* Created: 2024년 6월 02일 일요일
* Description: 엄청난 클래스
*/

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MouseHoverEventComponent : UIElementComponent
{

    [SerializeField] private UnityEvent _enterEvent;
    [SerializeField] private UnityEvent _exitEvent;

    protected override void Awake()
    {

        base.Awake();
        Element.OnMouseEnter += HandleEnter;
        Element.OnMouseExit += HandleExit;

    }

    private void HandleEnter()
    {

        _enterEvent?.Invoke();

    }

    private void HandleExit()
    {

        _exitEvent?.Invoke();

    }
}
