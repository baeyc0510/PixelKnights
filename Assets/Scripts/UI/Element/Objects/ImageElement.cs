/*
* Class: ImageElement
* Author: 최대원
* Created: 2024년 4월 20일 토요일
* Description: 이미지를 가지고 있는 UI요소
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class ImageElement : UIElement
{

    private Image _image;

    public Sprite Sprite
    {

        get
        {

            return _image.sprite;

        }

        set
        {

            _image.sprite = value;

        }

    }

    protected override void Awake()
    {

        base.Awake();
        _image = GetComponent<Image>();

    }

}
