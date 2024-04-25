/*
* Class: Manager_Sound
* Author: 최대원
* Created: 2024년 4월 24일 수요일
* Description: 설정UI의 볼륨 슬라이더
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum ESliderLoadType
{

    Main,
    SFX,
    BGM

}

public class SettingUI_VolumeSlider : UIElement
{

    [SerializeField] private ESliderLoadType _loadType;
    [SerializeField] private Slider _slider;

    protected override void Awake()
    {

        base.Awake();

        LoadVolume();

    }

    public void LoadVolume()
    {

        _slider.value = GetVolumeValue();

    }

    private float GetVolumeValue()
    {

        return _loadType switch
        {
            ESliderLoadType.Main => Managers.SoundManager.GetMainVolume(),
            ESliderLoadType.SFX => Managers.SoundManager.GetSFXVolume(),
            ESliderLoadType.BGM => Managers.SoundManager.GetBGMVolume(),
            _ => 1
        };

    }

}
