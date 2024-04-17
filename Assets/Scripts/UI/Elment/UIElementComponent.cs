/*
* Class: UIElementComponent
* Author: 최대원
* Created: 2024년 4월 17일 수요일
* Description: UIElement용 컴포넌트 
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(UIElement))]
public abstract class UIElementComponent : MonoBehaviour
{
    
    /// <summary>
    /// 현재 자신이 붙어있는 Element
    /// </summary>
    public UIElement Element { get; private set; }

    protected virtual void Awake()
    {
        
        Element = GetComponent<UIElement>();

    }

}
