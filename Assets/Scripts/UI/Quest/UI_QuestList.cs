/*
 * Class: UI_QuestList
 * Author: Yuchan Bae
 * Created: 2024년 8월 14일 수요일
 * Description: (Write DESCRIPTION)
 */

using QuestSystem;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using Utils;

namespace UI.Quest
{
    public class UI_QuestList : UIBase
    {
        private List<int> _completedQuests;
        
        private List<QuestInstance> _waitingQuests;
        private List<QuestInstance> _questsInProgress;
        
        
        private List<UI_QuestButton> _buttons = new List<UI_QuestButton>(); // 생성된 버튼들을 관리할 리스트
        [SerializeField] private GameObject _buttonPrefab;
        [SerializeField] private Transform _buttonLayout;
        [SerializeField] private GameObject _questInfoPrefab;

        protected override void Awake()
        {
            base.Awake();
            Managers.UIManager.AddUI(_questInfoPrefab);
        }

        private void Start()
        {
            Init();
        }

        private void OnEnable()
        {
            UpdateList();
        }

        private void Init()
        {
            Managers.QuestManager.BindCallbackOnQuestListUpdate(UpdateList);
            UpdateList();
        }

        private void UpdateList()
        {
            if (!gameObject.activeSelf)
            {
                return;
            }
            _completedQuests = Managers.QuestManager.CompletedQuests;
            _waitingQuests = Managers.QuestManager.WaitingQuests;
            _questsInProgress = Managers.QuestManager.QuestsInProgress;
            
            AdjustButtonCount();

            // 퀘스트 리스트를 순회하면서 버튼 텍스트 업데이트
            for (int i = 0; i < _completedQuests.Count; i++)
            {
                _buttons[i].InitButton(_completedQuests[i],true);
            }
            for (int i = _completedQuests.Count; i < _completedQuests.Count+_waitingQuests.Count; i++)
            {
                _buttons[i].InitButton(_waitingQuests[i-_completedQuests.Count].Id);
            }
            for (int i = _completedQuests.Count+_waitingQuests.Count; i < _buttons.Count; i++)
            {
                _buttons[i].InitButton(_questsInProgress[i- (_completedQuests.Count+_waitingQuests.Count)].Id);
            }
        }
        
        // 버튼 개수를 _quests 개수와 맞추는 함수
        private void AdjustButtonCount()
        {
            // 현재 버튼 개수가 _quests보다 많으면 초과된 버튼을 제거
            int totalCount = _questsInProgress.Count + _completedQuests.Count + _waitingQuests.Count;
            
            while (_buttons.Count > totalCount)
            {
                UI_QuestButton buttonToRemove = _buttons[_buttons.Count - 1];
                _buttons.RemoveAt(_buttons.Count - 1);
                Destroy(buttonToRemove.gameObject);
            }

            // 현재 버튼 개수가 _quests보다 적으면 부족한 만큼 버튼 생성
            while (_buttons.Count < totalCount)
            {
                UI_QuestButton newButton = Instantiate(_buttonPrefab, _buttonLayout).AddOrGetComponent<UI_QuestButton>();
                UI_EventHandler.BindEvent(newButton.gameObject, OnQuestButtonPressed, EUIEventType.PointerDown);
                _buttons.Add(newButton);
            }
        }

        private void OnQuestButtonPressed(PointerEventData evt)
        {
            if (_questInfoPrefab == null)
            {
                Debug.Log("UI_QuestList: QuestInfoPrefab is null");
                return;
            }
            
            UI_QuestButton pressedButton = evt.pointerPressRaycast.gameObject?.GetComponentInParent<UI_QuestButton>();
            
            if (pressedButton != null)
            {
                GameObject go = Managers.UIManager.ShowUI(_questInfoPrefab);
                UI_QuestInfo questInfoUI = go.AddOrGetComponent<UI_QuestInfo>();
                questInfoUI.Init(pressedButton.QuestId);
            }
        }
    }
}