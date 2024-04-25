/*
* Class: EnableComponent
* Author: 최대원
* Created: 2024년 4월 24일 수요일
* Description: Enable기능 스크립트
*/
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EnableComponent : UIElementComponent
{

    public event Action<bool> OnEnableValueChange;

    [SerializeField] private bool _enable = true;
    [SerializeField] private UnityEvent<bool> _onEnableValueChange;

    public bool Enable 
    {

        get
        {

            return _enable;

        }
        set
        {

            _enable = value;

            OnEnableValueChange?.Invoke(_enable);
            _onEnableValueChange?.Invoke(_enable);

        }

    }

    private void Start()
    {
        
        OnEnableValueChange?.Invoke(_enable);
        _onEnableValueChange?.Invoke(_enable);

    }

    /// <summary>
    /// Enable을 반전시킴
    /// </summary>
    public void ReverseEnable()
    {

        Enable = !Enable;

    }

}
