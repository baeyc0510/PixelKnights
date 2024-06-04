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
            if (_image == null) _image = GetComponent<Image>();
            return _image.sprite;

        }

        set
        {
            if (_image == null) _image = GetComponent<Image>();
            _image.sprite = value;

        }

    }

    public Color Color
    {

        get
        {
            if (_image == null) _image = GetComponent<Image>();
            return _image.color;

        }

        set
        {

            if(_image == null) _image = GetComponent<Image>();
            _image.color = value;

        }

    }

    public Material Material
    {

        get
        {
            if (_image == null) _image = GetComponent<Image>();
            return _image.material;

        }

        set
        {

            if (_image == null) _image = GetComponent<Image>();
            _image.material = value;

        }


    }
    protected override void Awake()
    {

        base.Awake();
        _image = GetComponent<Image>();
        _image.material = Instantiate(_image.material);

    }

}
