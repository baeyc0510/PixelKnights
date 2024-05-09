/*
* Class: PopUpUI_Controller
* Author: 최대원
* Created: 2024년 5월 10일 금요일
* Description: 엄청난 클래스
*/

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PopUpUI_Controller : MonoBehaviour
{

    [SerializeField] private UIElement _panel;
    [SerializeField] private TextElement _text;

    private Action _acceptCallBack;
    private Action _cancelCallBack;

    private void InitCallBack()
    {

        _acceptCallBack = null;
        _cancelCallBack = null;

    }

    public void PopUp(string text, Action accept, Action cancel)
    {

        _text.Text = text;
        _acceptCallBack = accept;
        _cancelCallBack = cancel;
        _panel.gameObject.SetActive(true);

    }

    public void Accept()
    {

        _acceptCallBack?.Invoke();
        _panel.gameObject.SetActive(false);

        InitCallBack();

    }

    public void Cancel()
    {

        _cancelCallBack?.Invoke();
        _panel.gameObject.SetActive(false);

        InitCallBack();

    }

}
