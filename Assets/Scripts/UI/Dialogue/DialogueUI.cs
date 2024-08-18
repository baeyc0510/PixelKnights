/*
 * Class: DialogueUI
 * Author: Yuchan Bae
 * Created: 2024년 8월 13일 화요일
 * Description: (Write DESCRIPTION)
 */

using DialogueSystem;
using Inputs;
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Utils;
namespace UI.Dialogue
{
    public class DialogueUI : UIElement, IDialogueUIInterface
    {
        [SerializeField] private TextElement _speakerNameText; // 화자 이름을 표시하는 Text 컴포넌트
        [SerializeField] private TextElement _dialogueText; // 대화 내용을 표시하는 Text 컴포넌트
        [SerializeField] private Transform _choiceContainer; // 선택지 버튼들이 배치될 부모 오브젝트
        [SerializeField] private GameObject  _choiceButtonPrefab; // 선택지 버튼 프리팹
        [SerializeField] private ImageElement _leftSpeakerImage;
        [SerializeField] private ImageElement _rightSpeakerImage;

        private bool _cleared = false;
        public void SetSpeakerSprite(Sprite sprite, ESpeakerPosition position)
        {
            if (position == ESpeakerPosition.Left)
            {
                if (sprite != null)
                {
                    _leftSpeakerImage.gameObject.SetActive(true);
                    _leftSpeakerImage.Sprite = sprite;
                    _leftSpeakerImage.Color = Color.white;
                }
                else
                {
                    _leftSpeakerImage.gameObject.SetActive(false);
                }

                if (_rightSpeakerImage.Sprite != null)
                {
                    _rightSpeakerImage.gameObject.SetActive(true);
                    _rightSpeakerImage.Color = Color.gray;    
                }
                else
                {
                    _rightSpeakerImage.gameObject.SetActive(false);
                }
            }
            else
            {
                if (sprite != null)
                {
                    _rightSpeakerImage.gameObject.SetActive(true);
                    _rightSpeakerImage.Sprite = sprite;
                    _rightSpeakerImage.Color = Color.white;
                }
                else
                {
                    _rightSpeakerImage.gameObject.SetActive(false);
                }

                if (_leftSpeakerImage.Sprite != null)
                {
                    _leftSpeakerImage.gameObject.SetActive(true);
                    _leftSpeakerImage.Color = Color.gray;    
                }
                else
                {
                    _leftSpeakerImage.gameObject.SetActive(false);
                }
            }
        }
        
        public void SetSpeakerName(string name)
        {
            _speakerNameText.Text = name;
        }

        public void SetDialogueText(string text)
        {
            _dialogueText.Text = text;
        }

        public void ClearChoices()
        {
            foreach (Transform child in _choiceContainer)
            {
                Destroy(child.gameObject);
            }
        }

        public void AddChoice(string choiceText, UnityAction onClickAction)
        {
            ButtonElement choiceButton = Instantiate(_choiceButtonPrefab, _choiceContainer).AddOrGetComponent<ButtonElement>();
            choiceButton.ButtonText.Text = choiceText;
            choiceButton.BindClickEvent(onClickAction);
        }

        public void StartDialogue()
        {
            _dialogueText.ShowText();
        }

        public void EndDialogue()
        {

        }

        public void ClearUI()
        {
            _speakerNameText.Text = "";
            _dialogueText.Text = "";
            _leftSpeakerImage.Sprite = null;
            _rightSpeakerImage.Sprite = null;
            _cleared = true;
        }

        private bool HasChoice()
        {
            return _choiceContainer.childCount > 0;
        }
        private void Update()
        {
            if (Managers.InputManager.GetKeyDown(EInputAction.Interact) && !_cleared)
            {
                if (!HasChoice() && _dialogueText.IsTextCompleted)
                {
                    Managers.DialogueManager.EndDialogue();
                }
                else
                {
                    _dialogueText.SetCurrentText(_dialogueText.Text);
                }
            }
            
            _choiceContainer.gameObject.SetActive(_dialogueText.IsTextCompleted);
            _cleared = false;
        }
    }
}