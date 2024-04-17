/*
* Class: TextElement
* Author: 최대원
* Created: 2024년 4월 17일 수요일
* Description: Text를 가지고 있는 UI요소
*/

using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


[RequireComponent(typeof(TextMeshProUGUI))]
public class TextElement : UIElement
{

    /// <summary>
    /// 요소가 가지고 있는 텍스트
    /// </summary>
    public TMP_Text TextComponent { get; private set; }

    /// <summary>
    /// 텍스트
    /// </summary>
    public string Text
    {

        get 
        {
            
            return TextComponent.text;

        }

        set
        {

            TextComponent.text = value;

        }

    }

    protected override void Awake()
    {

        base.Awake();

        TextComponent = GetComponent<TMP_Text>();

    }

}
