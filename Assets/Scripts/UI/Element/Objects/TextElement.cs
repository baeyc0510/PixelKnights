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

    public bool UseTextAnimation = false;
    [SerializeField] private float _textAnimDelay = 0.1f; // 글자 사이의 지연 시간
    
    private string _fullText; // 전체 텍스트를 저장할 변수
    private string _currentText = ""; // 현재 표시된 텍스트
    private Coroutine _showTextCoroutine;

    public bool IsTextCompleted
    {
        get
        {
            return _currentText == _fullText;
        }
    }
    
    /// <summary>
    /// 텍스트
    /// </summary>
    public string Text
    {
        get
        {
            return _fullText;
        }

        set
        {
            _fullText = value;
            if (!UseTextAnimation)
            {
                TextComponent.text = value;    
            }
            else
            {
                TextComponent.text = "";
            }
        }
    }

    public void SetCurrentText(string newText)
    {
        _currentText = newText;
    }

    protected override void Awake()
    {

        base.Awake();

        TextComponent = GetComponent<TMP_Text>();
        _fullText = TextComponent.text;
        
        if (UseTextAnimation)
        {
            TextComponent.text = "";
        }
    }

    public void ShowText()
    {
        if (!UseTextAnimation)
        {
            TextComponent.text = _fullText;
        }
        else
        {
            if (_showTextCoroutine != null)
            {
                StopCoroutine(_showTextCoroutine);
            }
            _showTextCoroutine = StartCoroutine(CoShowText());
        }
    }

    IEnumerator CoShowText()
    {
        for (int i = 0; i < _fullText.Length; i++)
        {
            _currentText = _fullText.Substring(0, i + 1);
            TextComponent.text = _currentText;
            yield return new WaitForSeconds(_textAnimDelay); // 각 글자 사이에 지연 시간
        }
    }
}
