/*
 * Class: UI_QuestInfo
 * Author: Yuchan Bae
 * Created: 2024년 8월 15일 목요일
 * Description: 퀘스트 정보 표시 UI
 */

using Character;
using Item;
using QuestSystem;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using Utils;

namespace UI.Quest
{
    public class UI_QuestInfo : UIBase
    {
        [SerializeField] private TextElement _questNameText;
        [SerializeField] private TextElement _questDescriptionText;
        [SerializeField] private Transform _questRewardsPreview;
        [SerializeField] private GameObject _previewSlotPrefab;
        [SerializeField] private ButtonElement _questClearButton;
        [SerializeField] private Sprite _goldSprite;

        private int _questId = -1;
        private List<UI_RewardPreviewSlot> _previewSlots = new List<UI_RewardPreviewSlot>();

        private void Start()
        {
            UI_EventHandler.BindEvent(_questClearButton.gameObject,OnButtonPressed, EUIEventType.PointerDown);
            Managers.QuestManager.BindCallbackOnQuestListUpdate(OnUpdateQuest);
            Managers.QuestManager.BindCallbackOnQuestProgressUpdate(OnUpdateQuest);
        }

        private void OnUpdateQuest()
        {
            Init(_questId);
        }

        private void OnButtonPressed(PointerEventData evt)
        {
            int result = Managers.QuestManager.TryFinishQuest(_questId); 
            if (result > 0)
            {
                gameObject.SetActive(false);
            }
            else if (result < 0)
            {
                _questClearButton.gameObject.SetActive(false);
            }
        }

        private void ClearContents()
        {
            for (int i = _previewSlots.Count - 1; i > -1; i--)
            {
                GameObject.Destroy(_previewSlots[i].gameObject);
            }
            _previewSlots.Clear();
            _questNameText.Text = "";
            _questDescriptionText.Text = "";
        }

        public void Init(int questId)
        {
            if (!gameObject.activeSelf)
            {
                return;
            }
            _questId = questId;
            ClearContents();
            
            QuestData questData = Managers.DataManager.GetQuestData(questId);
            if (questData == null)
            {
                return;
            }

            _questNameText.Text = questData.QuestName;
            _questDescriptionText.Text = questData.QuestDescription;

            if (questData.RewardGold > 0)
            {
                UI_RewardPreviewSlot newSlot = Instantiate(_previewSlotPrefab, _questRewardsPreview).AddOrGetComponent<UI_RewardPreviewSlot>();
                newSlot.SetSprite(_goldSprite);
                newSlot.SetAmount(questData.RewardGold);
                _previewSlots.Add(newSlot);
            }
            
            foreach (QuestRewardItem rewardItem in questData.RewardItems)
            {
                UI_RewardPreviewSlot newSlot = Instantiate(_previewSlotPrefab, _questRewardsPreview).AddOrGetComponent<UI_RewardPreviewSlot>();

                ItemData itemData = Managers.DataManager.GetItemData(rewardItem.ItemId);
                if (itemData != null)
                {
                    newSlot.SetSprite(itemData.ItemSprite);
                    newSlot.SetAmount(rewardItem.Amount);
                    _previewSlots.Add(newSlot);    
                }
            }

            if (Managers.QuestManager.CompletedQuests.Contains(questId))
            {
                _questClearButton.gameObject.SetActive(true);
            }
            else
            {
                _questClearButton.gameObject.SetActive(false);
            }
            
            string completedText = _questDescriptionText.Text;
            
            if (Managers.QuestManager.IsInProgress(questId))
            {
                QuestInstance questInstance =
                    Managers.QuestManager.QuestsInProgress.Find((instance => instance.Id == questId));
                completedText += "\n";
                completedText += questInstance.GetProgressText();
            }
            else if (Managers.QuestManager.IsWaiting(questId))
            {
                QuestInstance questInstance =
                    Managers.QuestManager.WaitingQuests.Find((instance => instance.Id == questId));
                
                CharacterData characterData = Managers.DataManager.GetCharacterData(questInstance.QuestSourceId);
                
                if (characterData != null)
                {
                    completedText += "\n";
                    completedText += questInstance.GetProgressText();
                    completedText += "\n";
                    completedText += $"{characterData.CharacterName}와(과) 대화하기";
                }
            }
            
            _questDescriptionText.Text = completedText;
        }
    }
}