/*
* Class: ButtonElement
* Author: 최대원
* Created: 2024년 4월 17일 수요일
* Description: 버튼기능을 하는 UI요소
*/

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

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

        OnMouseDown += HandleMouseDown;
        ButtonText = FindElement<TextElement>();

    }

    private void HandleMouseDown(PointerEventData.InputButton inputBtn)
    {

        if(inputBtn == PointerEventData.InputButton.Left)
        {

            _clickEvent?.Invoke();

        }

    }

}