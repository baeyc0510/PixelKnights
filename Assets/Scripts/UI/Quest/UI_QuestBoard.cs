/*
 * Class: UI_QuestBoard
 * Author: Yuchan Bae
 * Created: 2024년 8월 19일 월요일
 * Description: (Write DESCRIPTION)
 */

using Character;
using QuestSystem;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Utils;

namespace UI.Quest
{
    public class UI_QuestBoard : UIBase
    {
        private List<QuestInstance> _waitingQuests => Managers.QuestManager.WaitingQuests;
        private List<QuestInstance> _questsInProgress => Managers.QuestManager.QuestsInProgress;
        [SerializeField] private Transform _questsLayout;
        [SerializeField] private GameObject _textPrefab;
        
        [SerializeField] private Image _handle;
        [SerializeField] private Image _toggle;
        [SerializeField] private Sprite _boardOpenSprite;
        [SerializeField] private Sprite _boardCloseSprite;
        private bool _opened = false;
        private bool _canOpen = false;
        public bool Opened
        {
            get
            {
                return _opened;
            }
            set
            {
                _opened = value;
                UpdateHandleSprite();
            }
        }

        protected override void Awake()
        {
            base.Awake();
            UI_EventHandler.BindEvent(_toggle.gameObject,OnClickHandleBar,EUIEventType.PointerDown);
        }

        private void Start()
        {
            Init();
            StartCoroutine(LateOpen());
        }

        IEnumerator LateOpen()
        {
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();
            Opened = true;
            _canOpen = true;
        }
        

        private void OnClickHandleBar(PointerEventData evt)
        {
            Opened = !Opened;
        }

        private void UpdateHandleSprite()
        {
            if (_opened)
            {
                _handle.sprite = _boardOpenSprite;
                UpdateLayoutActive(true);
            }
            else
            {
                _handle.sprite = _boardCloseSprite;
                UpdateLayoutActive(false);
            }
        }

        private void UpdateLayoutActive(bool shouldActive = true)
        {
            bool canActive = _waitingQuests.Count > 0 || _questsInProgress.Count > 0;
            
            if (shouldActive && canActive)
            {
                _questsLayout.gameObject.SetActive(true);
            }
            else
            {
                _questsLayout.gameObject.SetActive(false);
            }
        }
        
        private void Init()
        {
            Managers.QuestManager.BindCallbackOnQuestListUpdate(UpdateList);
            Managers.QuestManager.BindCallbackOnQuestProgressUpdate(UpdateProgress);
            _questsLayout.gameObject.SetActive(true);
            UpdateList();
        }
        
        private void UpdateProgress()
        {
            if (!gameObject.activeSelf)
            {
                return;
            }
            
            List<TMP_Text> texts = new List<TMP_Text>();
            foreach (Transform child in _questsLayout)
            {
                if (child.TryGetComponent<TMP_Text>(out TMP_Text text))
                {
                    texts.Add(text);
                }
            }

            if (texts.Count == 0)
            {
                UpdateLayoutActive(false);
                return;
            }

            for (int i = 0; i < _waitingQuests.Count; i++)
            {
                if (texts.IsValidIndex(i))
                {
                    texts[i].text = MakeTextContent(_waitingQuests[i]);
                }
            }

            for (int i = 0; i < _questsInProgress.Count; i++)
            {
                if (texts.IsValidIndex(_waitingQuests.Count+i))
                {
                    texts[_waitingQuests.Count+i].text = MakeTextContent(_questsInProgress[i]);
                }
            }
            
            UpdateLayoutActive(Opened);
        }

        private void UpdateList()
        {
            if (!gameObject.activeSelf)
            {
                return;
            }
            
            foreach (Transform child in _questsLayout)
            {
                Destroy(child.gameObject);
            }
            
            foreach (var quest in _waitingQuests)
            {
                GameObject newGameObject = Instantiate(_textPrefab, _questsLayout);
            }
            foreach (var quest in _questsInProgress)
            {
                GameObject newGameObject = Instantiate(_textPrefab, _questsLayout);
            }
            UpdateLayoutActive(Opened);
        }

        private void LateUpdate()
        {
            if (_canOpen)
            {
                UpdateProgress();    
            }
        }

        private string MakeTextContent(QuestInstance questInstance)
        {
            if (questInstance == null)
            {
                return String.Empty;
            }
            string completedText = $"<color=#RRGGBB>{questInstance.Data.QuestName}</color>\n";
            
            if (Managers.QuestManager.IsInProgress(questInstance.Id))
            {
                completedText += questInstance.GetProgressText();
            }
            else if (Managers.QuestManager.IsWaiting(questInstance.Id))
            {
                CharacterData characterData = Managers.DataManager.GetCharacterData(questInstance.QuestSourceId);
                
                if (characterData != null)
                {
                    completedText += $"{characterData.CharacterName}와(과) 대화하기";
                }
            }

            return completedText;
        }
    }
}