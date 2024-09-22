/*
 * Class: NPCBase
 * Author: Yuchan Bae
 * Created: 2024년 8월 13일 화요일
 * Description: NPC의 기반이 되는 클래스
 */

using Character;
using Character.NPC;
using Character.Player;
using CustomEvents;
using DialogueSystem;
using GameplayTagSystem;
using GameplayTagSystem.Event;
using Interaction;
using QuestSystem;
using System;
using System.Collections.Generic;
using UI;
using UI.Quest;
using UnityEngine;
using UnityEngine.UI;
using Utils;

public class NPCBase : SceneObject, IInteractable, IDialogueSystemInterface, IQuestSourceInterface
{
    [SerializeField] private int _characterId = -1; 
    private CharacterData _characterData;
    private NPCSaveData _saveData;

    protected NPCSaveData SaveData
    {
        get
        {
            if (_saveData == null)
            {
                Debug.Log("Invalid save data, check character ID! ObjectName: "+gameObject.name);
            }

            return _saveData;
        }
    }
    
    [SerializeField] private int _defaultDialogueId = -1;
    private List<NPCQuest> _questList = new List<NPCQuest>();
    private UI_ChatBox _chatBox;
    private Image _questNotification;
    protected SceneObject InteractionTarget = null;
    public int CharacterId => _characterId;

    [SerializeField] private int _startupChatId = -1;
    public int CurrentChatId
    {
        get
        {
            return SaveData.CurrentChatId;
        }
        set
        {
            SaveData.CurrentChatId = value;
        }
    }
    
    protected override bool Initialize()
    {
        if (!base.Initialize())
        {
            return false;
        }

        Canvas canvas = GetComponentInChildren<Canvas>();
        Transform noti = canvas.transform.Find("Image_Notification");
        if (noti == null)
        {
            Debug.Log("Image_Notification should be added");
        }
        else
        {
            _questNotification = noti.GetComponent<Image>();    
        }
        Transform chat = canvas.transform.Find("ChatBox");
        if (chat == null)
        {
            Debug.Log("ChatBox should be added");
        }
        else
        {
            _chatBox = chat.GetComponent<UI_ChatBox>();    
        }
        
        CharacterData characterData = Managers.DataManager.GetCharacterData(CharacterId);
        if (characterData == null)
        {
            return false;
        }

        _characterData = characterData;

        _saveData = Managers.Gameplay.GetGameState().LoadState<NPCSaveData>(gameObject, _characterId);
        
        _questList = new List<NPCQuest>(characterData.NpcQuests);

        if (_saveData.QuestList.Count > 0)
        {
            foreach (NPCQuest savedQuest in _saveData.QuestList)
            {
                foreach (var quest in _questList)
                {
                    if (quest.QuestId == savedQuest.QuestId)
                    {
                        quest.QuestState = savedQuest.QuestState;
                    }
                }
            }
        }

        foreach (NPCQuest quest in _questList)
        {
            if (quest.QuestState == ENPCQuestState.InProgress)
            {
                Managers.QuestManager.GiveQuest(this,quest.QuestId);    
            }
        }
        
        if (_saveData.HasDestroyed)
        {
            Destroy(gameObject);
            return false;
        }

        if (CurrentChatId == -1)
        {
            CurrentChatId = _startupChatId;
        }
        
        return true;
    }

    protected override void Start()
    {
        base.Start();
        Managers.QuestManager.BindCallbackOnQuestUnlock(UnlockQuest);
        Managers.QuestManager.BindCallbackOnSourceQuestCompleted(CharacterId,OnCompleteQuest);
        Managers.QuestManager.BindCallbackOnQuestFinished(OnQuestFinished);
        UpdateQuestIcon();
        gameObject.SetActive(SaveData.IsGameObjectEnabled);
    }



    public void SetNpcEnable()
    {
        gameObject.SetActive(true);
        SaveData.IsGameObjectEnabled = true;
    }
    
    protected override void OnEnable()
    {
        base.OnEnable();
        SaveData.IsGameObjectEnabled = true;
    }

    protected virtual void OnDestroy()
    {
        SaveData.HasDestroyed = true;
    }

    public void DestroyNPC(float delay = 0.0f)
    {
        EndInteraction();
        Destroy(gameObject,delay);
    }
    
    public virtual void Interact(SceneObject target)
    {
        if (target is not PlayerBase)
        {
            EndInteraction();
            return;
        }
        
        _chatBox.SetNpcChatAndPlay(null);
        
        InteractionTarget = target;
        
        Managers.QuestManager.NotifyQuestEvent(new QuestNotify(EQuestConditionType.TalkNPC,_characterId));
        
        int dialogueId = _defaultDialogueId;

        foreach (NPCQuest quest in _questList)
        {
            if (quest.QuestState == ENPCQuestState.InProgress)
            {
                if (!quest.Chosen)
                {
                    dialogueId = quest.StartQuestDialogueId;    
                }
                else
                {
                    DialogueData dialogueData = Managers.DataManager.GetDialogueData(quest.StartQuestDialogueId);
                    bool flag = false;
                    
                    foreach (var dialogue in dialogueData.Dialogues)
                    {
                        foreach (var choice in dialogue.Choices)
                        {
                            if (choice.ChoiceId == quest.StartChoiceId)
                            {
                                dialogueId = choice.NextDialogueId;
                                flag = true;
                                break;
                            }
                        }
                        if (flag)
                        {
                            break;
                        }
                    }
                }
                break;
            }
        }
        foreach (NPCQuest quest in _questList)
        {
            if (quest.QuestState == ENPCQuestState.Unlocked)
            {
                dialogueId =quest.StartQuestDialogueId;
                break;
            }
        }
        foreach (NPCQuest quest in _questList)
        {
            if (quest.QuestState == ENPCQuestState.Completed)
            {
                dialogueId = quest.CompleteQuestDialogueId;
                if (dialogueId == -1)
                {
                    Managers.QuestManager.CompleteWaitingQuest(quest.QuestId);
                    UI_QuestInfo infoUI = Managers.UIManager.GetUI<UI_QuestInfo>();
                    if (infoUI != null)
                    {
                        Managers.UIManager.ShowUI(infoUI);
                        infoUI.Init(quest.QuestId);
                    }

                    if (Managers.QuestManager.IsCompletedOrFinished(quest.QuestId))
                    {
                        quest.QuestState = ENPCQuestState.Finished;
                    }
                }
                break;
            }
        }

        if (dialogueId > 0)
        {
            StartDialogue(dialogueId);
        }
        else
        {
            EndInteraction();
        }
    }
    public virtual void StartDialogue(int dialogueId)
    {
        Managers.DialogueManager.BeginDialogue(this,dialogueId);
    }
    public virtual void EndDialogue(int dialogueId, int choiceId, bool hasNextDialogue)
    {
        foreach (NPCQuest quest in _questList)
        {
            // StartDialogue 였을 경우
            if (dialogueId == quest.StartQuestDialogueId)
            {
                // StartChoiceId가 지정된 경우 choiceId와 확인
                if (quest.StartChoiceId != -1 && quest.StartChoiceId != choiceId)
                {
                    break;
                }
                
                Managers.QuestManager.GiveQuest(this,quest.QuestId);
                if (quest.QuestState == ENPCQuestState.Unlocked)
                {
                    quest.QuestState = ENPCQuestState.InProgress;
                    quest.Chosen = true;
                }
                break;
            }
            else if (dialogueId == quest.CompleteQuestDialogueId)
            {
                if (quest.CompleteChoiceId != -1 && quest.CompleteChoiceId != choiceId)
                {
                    break;
                }
                
                if (Managers.QuestManager.IsWaiting(quest.QuestId))
                {
                    Managers.QuestManager.CompleteWaitingQuest(quest.QuestId);
                }

                if (Managers.QuestManager.IsCompleted(quest.QuestId))
                {
                    quest.QuestState = ENPCQuestState.Finished;
                    UI_QuestInfo infoUI = Managers.UIManager.GetUI<UI_QuestInfo>();
                    if (infoUI != null)
                    {
                        Managers.UIManager.ShowUI(infoUI);
                        infoUI.Init(quest.QuestId);
                    }
                }
                break;
            }
        }

        UpdateQuestIcon();
        
        if (!hasNextDialogue)
        {
            EndInteraction();    
        }
    }

    public virtual void EndInteraction()
    {
        if (InteractionTarget is CharacterBase targetCharacter)
        {
            GameplayLibrary.EndInteraction(targetCharacter);
        }

        InteractionTarget = null;
    }

    public virtual void OnCompleteQuest(int questId)
    {
        foreach (NPCQuest quest in _questList)
        {
            if (quest.QuestState != ENPCQuestState.Finished &&  quest.QuestId == questId)
            {
                quest.QuestState = ENPCQuestState.Completed;
            }
        }

        UpdateQuestIcon();
    }
    
    private void OnQuestFinished(int questId)
    {
        bool found = false;
        foreach (NPCQuest quest in _questList)
        {
            if (questId == quest.QuestId)
            {
                quest.QuestState = ENPCQuestState.Finished;
                found = true;
            }
        }

        if (found)
        {
            UpdateQuestIcon();    
        }
    }
    
    public virtual void UpdateQuestIcon()
    {
        bool shouldShowIcon = false;
        
        foreach (NPCQuest quest in _questList)
        {
            if (quest.QuestState == ENPCQuestState.Unlocked)
            {
                shouldShowIcon = true;
                break;
            }
            if (quest.QuestState == ENPCQuestState.Completed)
            {
                shouldShowIcon = true;
                break;
            }
        }

        if (_questNotification != null)
        {
            SetNotificationActive(shouldShowIcon);
        }
    }

    protected void SetNotificationActive(bool shouldActive)
    {
        if (_questNotification != null)
        {
            _questNotification.gameObject.SetActive(shouldActive);
        }
    }

    protected virtual void UnlockQuest(int questId)
    {
        foreach (NPCQuest quest in _questList)
        {
            if (quest.QuestId == questId && quest.QuestState == ENPCQuestState.Locked)
            {
                quest.QuestState = ENPCQuestState.Unlocked;
            }
        }

        UpdateQuestIcon();
    }

    public void ShowChatBox(int chatId = -1)
    {
        if (chatId != -1)
        {
            CurrentChatId = chatId;
        }
        
        if (_chatBox == null || _characterData == null)
        {
            return;
        }
        
        NPCChat npcChat = _characterData.NpcChats?.Find((chat => chat.ChatId == CurrentChatId));
        if (npcChat != null)
        {
            _chatBox.SetNpcChatAndPlay(npcChat);
        }
    }
}