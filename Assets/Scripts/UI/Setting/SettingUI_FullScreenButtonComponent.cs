/*
* Class: SettingUI_FullScreenButtonComponent
* Author: 최대원
* Created: 2024년 4월 25일 목요일
* Description: 설정 창 전체화면 버튼 컴포넌트
*/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(EnableComponent))]
public class SettingUI_FullScreenButtonComponent : UIElementComponent
{

    protected override void Awake()
    {

        base.Awake();

        GetComponent<EnableComponent>().Enable = Managers.SaveManager.Data.FullScreen;

    }

}
