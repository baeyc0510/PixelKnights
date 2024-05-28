/*
* Class: UISoundHander
* Author: 최대원
* Created: 2024년 05월 28일 화요일
* Description: UI에서 소리를 나오게 관리
*/

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(UIElement))]
public class UISoundHander : SoundHandlerBase
{

    private UIElement ownerElement;

    private void Awake()
    {
        
        ownerElement = GetComponent<UIElement>();
        ownerElement.OnMouseDown += HandleMouseDown;

    }

    private void HandleMouseDown(PointerEventData.InputButton inputBtn)
    {

        PlaySound();

    }

    private void OnDestroy()
    {

        if(ownerElement != null)
        {

            ownerElement.OnMouseDown -= HandleMouseDown;

        }

    }

}
