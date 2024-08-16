/*
* Class: HoverColorChanger
* Author: 최대원
* Created: 2024년 6월 04일 화요일
* Description: 마우스 호버시 컬러 바뀜
*/

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class HoverColorChanger : MouseHoverEventComponent
{

    private readonly int HASH_TINT = Shader.PropertyToID("_StrongTintFade");

    [SerializeField] private float _targetTint;
    [SerializeField] private float _time;

    private ImageElement _image;
    private Coroutine _coroutine;

    private void Start()
    {
        _image = Element as ImageElement;
    }

    protected override void HandleEnter(PointerEventData evt)
    {
        base.HandleEnter(evt);
        if(_coroutine != null) StopCoroutine(_coroutine);

        _coroutine = StartCoroutine(TintSettingCo(_targetTint));
    }


    protected override void HandleExit(PointerEventData evt)
    {
        base.HandleExit(evt);
        if (_coroutine != null) StopCoroutine(_coroutine);

        _coroutine = StartCoroutine(TintSettingCo(0));
    }
    
    private IEnumerator TintSettingCo(float target)
    {
        float per = 0;

        while(per < 1)
        {

            per += Time.unscaledDeltaTime / _time;

            _image.Material.SetFloat(HASH_TINT, Mathf.Lerp(0, target, per));

            yield return null;

        }

    }

}
