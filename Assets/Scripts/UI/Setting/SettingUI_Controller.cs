/*
* Class: SettingUI_Controller
* Author: 최대원
* Created: 2024년 4월 20일 토요일
* Description: 설정 UI를 조작하는 스크립트
*/

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingUI_Controller : UIElement
{

    [SerializeField] private SettingUI_KeyBinding _keyBindingPrefab;
    [SerializeField] private UIElement _keyBindingParent;
    [SerializeField] private List<string> _nonBinding;

    public bool IsBinding { get; set; }

    protected override void Awake()
    {

        base.Awake();

        SettingInput();

    }

    private void SettingInput()
    {

        DefaultInputs action = new();

        foreach (var item in action.DefaultContext.Get())
        {

            if (_nonBinding.Contains(item.name)) continue;

            var clone = _keyBindingParent.CloneElement(_keyBindingPrefab);
            clone.SetInputAction(item, this);

        }

    }

    /// <summary>
    /// 전체화면 설정
    /// </summary>
    /// <param name="value"></param>
    public void SetScreen(bool value)
    {

        int width = Screen.width;
        int height = Screen.height;

        Screen.SetResolution(width, height, value);

    }


    public void SetSFXVolume(float value)
    {

        Managers.SoundManager.SetSFXVolume(value);

    }

    public void SetBGMVolume(float value)
    {

        Managers.SoundManager.SetBGMVolume(value);

    }

    public void SetMainVolume(float value)
    {

        Managers.SoundManager.SetMainVolume(value);

    }

}