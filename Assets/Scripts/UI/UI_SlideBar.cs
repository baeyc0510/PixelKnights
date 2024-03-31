using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_SlideBar : UIBase
{
    private Image _image;
    public float currentValue = 50f;
    public float maxValue = 50f;
    
    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    private void LateUpdate()
    {
        float ratio = currentValue / maxValue;
        _image.fillAmount = ratio;
    }
}
