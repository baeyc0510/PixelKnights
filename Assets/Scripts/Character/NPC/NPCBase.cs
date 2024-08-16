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
using Interaction;
using QuestSystem;
using System;
using System.Collections.Generic;
using UI.Quest;
using UnityEngine;

public class NPCBase : SceneObject, IInteractable, IDialogueSystemInterface, IQuestSystemInterface
{
    [SerializeField] private int _characterId = -1; 
    private CharacterData _characterData;
    
    private SceneObject _interactionTarget = null;
    [SerializeField] private int _defaultDialogueId = -1;
    private List<NPCQuest> _questList = new List<NPCQuest>();

    public int CharacterId => _characterId;

    protected override bool Initialize()
    {
        base.Initialize();

        CharacterData characterData = Managers.DataManager.GetCharacterData(CharacterId);
        if (characterData == null)
        {
            return false;
        }

        _questList = new List<NPCQuest>(characterData.NpcQuests);
        return true;
    }

    protected override void Start()
    {
        base.Start();
        Managers.QuestManager.BindCallbackOnQuestUnlock(UnlockQuest);
        Managers.QuestManager.BindCallbackOnQuestCompleted(CompleteQuest);
    }

    public void Interact(SceneObject target)
    {
        if (target is not PlayerBase)
        {
            EndInteraction();
            return;
        }
        
        _interactionTarget = target;
        
        Managers.QuestManager.NotifyQuestEvent(new QuestNotify(EQuestConditionType.TalkNPC,_characterId));
        
        int dialogueId = _defaultDialogueId;
        
        foreach (NPCQuest quest in _questList)
        {
            if (quest.QuestState == ENPCQuestState.Completed)
            {
                dialogueId = quest.CompleteQuestDialogueId;
                break;
            }
            
            if (quest.QuestState == ENPCQuestState.Unlocked)
            {
                dialogueId =quest.StartQuestDialogueId;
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
    public void StartDialogue(int dialogueId)
    {
        Managers.DialogueManager.BeginDialogue(this,dialogueId);
    }

    public void EndDialogue(int dialogueId)
    {
        // StartDialogue 였을 경우
        foreach (NPCQuest quest in _questList)
        {
            if (dialogueId == quest.StartQuestDialogueId)
            {
                Managers.QuestManager.GiveQuest(this,quest.QuestId);
                if (quest.QuestState == ENPCQuestState.Unlocked)
                {
                    quest.QuestState = ENPCQuestState.InProgress;    
                }
                break;
            }

            if (dialogueId == quest.CompleteQuestDialogueId)
            {
                quest.QuestState = ENPCQuestState.Finished;
                
                if (Managers.QuestManager.IsWaiting(quest.QuestId))
                {
                    Managers.QuestManager.CompleteWaitingQuest(quest.QuestId);
                    UI_QuestInfo infoUI = Managers.UIManager.GetUI<UI_QuestInfo>();
                    if (infoUI != null)
                    {
                        Managers.UIManager.ShowUI(infoUI);
                        infoUI.Init(quest.QuestId);
                    }
                }
            }
        }
        
        EndInteraction();
    }

    public void EndInteraction()
    {
        if (_interactionTarget is CharacterBase targetCharacter)
        {
            targetCharacter.GetAbilitySystemComponent().NotifyEvent(EEventNames.EndInteraction);
        }

        _interactionTarget = null;
    }

    public void CompleteQuest(int sourceId,int questId)
    {
        if (sourceId == _characterId)
        {
            foreach (NPCQuest quest in _questList)
            {
                if (questId == quest.QuestId)
                {
                    quest.QuestState = ENPCQuestState.Completed;
                }
            }    
        }
    }
    
    

    public void UpdateQuestIcon()
    {
        bool shouldShowIcon = false;
        
        foreach (NPCQuest quest in _questList)
        {
            if (quest.QuestState == ENPCQuestState.Unlocked)
            {
                shouldShowIcon = true;
                break;
            }
        }
    }

    public void UnlockQuest(int questId)
    {
        foreach (NPCQuest quest in _questList)
        {
            if (quest.QuestId == questId && quest.QuestState == ENPCQuestState.Locked)
            {
                quest.QuestState = ENPCQuestState.Unlocked;
            }
        }
    }
}