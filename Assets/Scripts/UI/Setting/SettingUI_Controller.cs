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
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SettingUI_Controller : UIElement
{

    [SerializeField] private SettingUI_KeyBinding _keyBindingPrefab;
    [SerializeField] private UIElement _keyBindingParent;
    [SerializeField] private UIElement _sliderParent;
    [SerializeField] private EnableComponent _fullScreenBtn;
    [SerializeField] private List<string> _nonBinding;

    private List<SettingUI_VolumeSlider> _sliders;
    private DefaultInputs _action;
    private PopUpUI_Controller _popUp;

    public bool IsBinding { get; set; }

    protected override void Awake()
    {

        base.Awake();

        SettingInput();
        _popUp = FindObjectOfType<PopUpUI_Controller>();

    }

    private void Start()
    {
        
        _sliders = _sliderParent.QueryElement<SettingUI_VolumeSlider>();

    }

    private void SettingInput()
    {

        _action = Managers.InputManager.GetInputs();

        var json = Managers.SaveManager.LoadInputData();

        if(json != string.Empty)
        {

            _action.LoadBindingOverridesFromJson(json);

        }

        foreach (var item in _action.Gameplay.Get())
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

    public void ResetData()
    {

        _popUp.PopUp("재설정합니까?", Accept, null);

        void Accept()
        {

            Managers.SaveManager.ResetData();

            _keyBindingParent.Clear();
            SettingInput();

            _fullScreenBtn.Enable = true;
            SetScreen(true);

            foreach (var item in _sliders)
            {

                item.LoadVolume();

            }

        }

    }

    public void Save()
    {

        _popUp.PopUp("저장합니까?", Accept, null);

        void Accept()
        {

            var data = Managers.SaveManager.Data;

            data.MainVolume = Managers.SoundManager.GetMainVolume();
            data.BGMVolume = Managers.SoundManager.GetBGMVolume();
            data.SFXVolume = Managers.SoundManager.GetSFXVolume();
            data.FullScreen = _fullScreenBtn.Enable;

            Managers.SaveManager.SaveData();
            Managers.SaveManager.SaveInputData(_action.SaveBindingOverridesAsJson());

        }

    }

    public void Cancel()
    {

        _popUp.PopUp("변경사항을 취소합니까?", Accept, null);

        void Accept()
        {


            var data = Managers.SaveManager.Data;

            SetMainVolume(data.MainVolume);
            SetBGMVolume(data.BGMVolume);
            SetSFXVolume(data.SFXVolume);
            _fullScreenBtn.Enable = data.FullScreen;

            _keyBindingParent.Clear();
            SettingInput();

            foreach (var item in _sliders)
            {

                item.LoadVolume();

            }

        }

    }

    public void GoToIntro()
    {

        SceneManager.LoadScene("IntroScene");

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