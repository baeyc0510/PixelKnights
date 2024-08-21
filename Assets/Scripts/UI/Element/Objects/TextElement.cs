/*
 * Class: TextElement
 * Author: 최대원
 * Created: 2024년 4월 17일 수요일
 * Description: Text를 가지고 있는 UI요소
 */

using System;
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

    private bool _isTextCompleted = false;

    public string CurrentText => _currentText;
    public bool IsTextCompleted
    {
        get
        {
            if (!UseTextAnimation)
            {
                return true;
            }

            return _isTextCompleted;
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
            _currentText = String.Empty;
            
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

    public void SetTextAndShow(string newText)
    {
        if (_showTextCoroutine != null)
        {
            StopCoroutine(_showTextCoroutine);
        }
        gameObject.SetActive(true);
        Text = newText;
        ShowText();
    }

    public void SetCurrentText(string newText)
    {
        if (_showTextCoroutine != null)
        {
            StopCoroutine(_showTextCoroutine);
        }

        _fullText = newText;
        _currentText = ReplaceTagsInText(_fullText);
        _isTextCompleted = true;
        TextComponent.text = _currentText;
    }

    protected override void Awake()
    {

        base.Awake();

        TextComponent = GetComponent<TMP_Text>();
        _fullText = TextComponent.text;
    }

    private void Start()
    {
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
        _isTextCompleted = false;
        bool insideTag = false; // 태그 안에 있는지 여부를 추적하는 플래그
        string tagContent = ""; // 태그 안의 내용을 저장할 변수

        for (int i = 0; i < _fullText.Length; i++)
        {
            char currentChar = _fullText[i];

            if (currentChar == '<')
            {
                insideTag = true;
                tagContent = ""; // 태그 내용 초기화
            }

            // 태그 외부에 있을 때만 텍스트 업데이트
            if (!insideTag)
            {
                _currentText += currentChar;
            }
            
            if (insideTag)
            {
                tagContent += currentChar;
                if (currentChar == '>')
                {
                    insideTag = false;

                    // 태그 이름과 값을 추출
                    var (tagName, tagValue) = ExtractTagNameAndValue(tagContent);

                    _currentText += GetTextMatchTag(tagName, tagValue);
                    
                }
                continue; // 태그 내에서는 텍스트 업데이트를 하지 않음
            }
            
            TextComponent.text = _currentText;
            yield return new WaitForSeconds(_textAnimDelay); // 각 글자 사이에 지연 시간
        }

        _isTextCompleted = true;

    }
    
    public static (string tagName, string tagValue) ExtractTagNameAndValue(string tagContent)
    {
        // 태그 내용이 "tag: value" 형태인지 확인
        int colonIndex = tagContent.IndexOf(':');
    
        if (colonIndex > 0)
        {
            // ':'가 있는 경우 태그 이름과 값을 추출
            string tagName = tagContent.Substring(1, colonIndex - 1); // '<' 이후부터 ':' 이전까지
            string tagValue = tagContent.Substring(colonIndex + 1).Trim('>', ' '); // ':' 이후부터 끝까지
            return (tagName.Trim(), tagValue.Trim());
        }
        else
        {
            // ':'가 없는 경우 태그 이름만 추출하고 값은 빈 문자열 반환
            string tagName = tagContent.Trim('<', '>').Trim(); // '<', '>'를 제거하고 공백 제거
            return (tagName, string.Empty);
        }
    }

    public static string GetTextMatchTag(string tagName, string tagValue)
    {
        if (tagName == "key")
        {
            // Managers.InputManager를 통해 키 바인딩 가져오기
            string boundKey = Managers.InputManager.GetFirstBoundKey(tagValue);
            // 현재 텍스트에 키 바인딩 추가
            return $"'{boundKey}'";
        }
        else if (!String.IsNullOrEmpty(tagName))
        {
            if (!String.IsNullOrEmpty(tagValue))
            {
                return $"<{tagName}:{tagValue}>";
            }
            return $"<{tagName}>";
        }
        
        return String.Empty;
    }
    
    public static string ReplaceTagsInText(string fullText)
    {
        int startIndex = 0;
        while ((startIndex = fullText.IndexOf('<', startIndex)) != -1)
        {
            // 끝나는 태그 위치를 찾기
            int endIndex = fullText.IndexOf('>', startIndex);
            if (endIndex == -1)
            {
                // 태그가 올바르게 닫히지 않음
                break;
            }

            // 태그 내용 추출 (예: <key: jump>)
            string tagContent = fullText.Substring(startIndex, endIndex - startIndex + 1);

            // 태그 이름과 값을 추출
            var (tagName, tagValue) = ExtractTagNameAndValue(tagContent);

            // 태그 변환
            string replacement = GetTextMatchTag(tagName, tagValue);

            // 원본 텍스트에서 태그를 변환된 내용으로 대체
            fullText = fullText.Substring(0, startIndex) + replacement + fullText.Substring(endIndex + 1);

            // 다음 태그로 이동
            startIndex += replacement.Length;
        }

        return fullText;
    }
}
