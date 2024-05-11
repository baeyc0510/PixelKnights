/*
* Class: EnableSpriteChangerComponent
* Author: 최대원
* Created: 2024년 4월 24일 수요일
* Description: 활성화 상태 에 따라 스프라이트를 변환하는 스크립트
*/
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ImageElement))]
[RequireComponent(typeof(EnableComponent))]
public class EnableSpriteChangerComponent : UIElementComponent
{

    [Header("EnableSprite")]
    [SerializeField] private Sprite _enableSprite;
    [Header("DisableSprite")]
    [SerializeField] private Sprite _disableSprite;

    private EnableComponent _enableCompo;
    private ImageElement _imageElement;

    protected override void Awake()
    {

        base.Awake();

        _enableCompo = GetComponent<EnableComponent>();
        _imageElement = Element as ImageElement;

        _enableCompo.OnEnableValueChange += HandleEnableChanged;

    }

    private void HandleEnableChanged(bool value)
    {

        var targetSprite = value ? _enableSprite : _disableSprite;

        _imageElement.Color = targetSprite == null ? new Color(1, 1, 1, 0) : Color.white;

        _imageElement.Sprite = targetSprite;

    }

}
