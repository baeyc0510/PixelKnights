/*
* Class: TalkUI_Controller
* Author: 최대원
* Created: 2024년 4월 19일 금요일
* Description: 대화창 UI
*/

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TalkUI_Controller : UIElement
{

    [SerializeField] private TextElement _nameElement;
    [SerializeField] private TextElement _textElement;
    [SerializeField] private Image _talkImage; //나중에 UIElement로
    [SerializeField] private float _textAddTime = 0.05f;

    /// <summary>
    /// 문자 하나가 더해 졌을때
    /// </summary>
    public event Action OnCharAdd;

    /// <summary>
    /// 대화 UI 설정
    /// </summary>
    public IEnumerator SetUpUI(string name, string text, Sprite talkSprite)
    {
        _textElement.Text = "";
        _nameElement.Text = name;
        _talkImage.sprite = talkSprite;

        foreach(var item in text)
        {

            _textElement.Text += item;
            OnCharAdd?.Invoke();

            yield return new WaitForSeconds(_textAddTime);

        }

    }

    /// <summary>
    /// 대화 텍스트를 즉시 설정
    /// </summary>
    public void SetUpUIImmediate(string name, string text, Sprite talkSprite)
    {

        _nameElement.Text = name;
        _textElement.Text = text;
        _talkImage.sprite = talkSprite;

    }

}
