/*
 * Class: Manager_Dialogue
 * Author: Yuchan Bae
 * Created: 2024년 8월 13일 화요일
 * Description: Dialogue System Manager, 대화 시작, 종료, 대화 UI를 관리
 */


using Character;
using CustomEvents;
using Database;
using DialogueSystem;
using UI.Dialogue;
using UnityEngine;
using Utils;

public class Manager_Dialogue
{
    private IDialogueSystemInterface _source;
    private int _currentDialogueId;
    private DialogueData _currentDialogueData;
    private DialogueUI _dialogueUIObject;
    private int _currentDialogueIndex;
    
    
    // 현재 대화중인 상태인지 반환
    public bool IsInConversation => _currentDialogueId > 0;

    /// <summary>
    /// 대화 시작 함수
    /// </summary>
    /// <param name="source">대화 유발자</param>
    /// <param name="dialogueId">DialogueId</param>
    public void BeginDialogue(IDialogueSystemInterface source, int dialogueId)
    {
        if (dialogueId == -1 || IsInConversation)
        {
            source.EndDialogue(-1);
            return;
        }
        _currentDialogueData = Managers.DataManager.GetDialogueData(dialogueId);
        
        if (_currentDialogueData != null)
        {
            _source = source;
            _currentDialogueId = _currentDialogueData.DialogueId;
            _currentDialogueIndex = 0;
            StartDialogue(_currentDialogueIndex);
        }
        else
        {
            source.EndDialogue(dialogueId);
        }
    }

    /// <summary>
    /// 대화 종료 함수
    /// </summary>
    /// <param name="shouldSkip">true일 경우 남은 대화가 있어도 바로 종료</param>
    /// <param name="choiceId">선택지에 의해 대화가 종료된 경우 choiceId 전달</param>
    /// <param name="hasNextDialogue">선택지에 의해 다음 대화가 존재하는 경우 true</param>
    public void EndDialogue(bool shouldSkip = false, int choiceId = -1, bool hasNextDialogue = false)
    {
        if (_currentDialogueData != null)
        {
            if (_currentDialogueData.Dialogues.IsValidIndex(_currentDialogueIndex))
            {
                Dialogue dialogue = _currentDialogueData.Dialogues[_currentDialogueIndex];
                MonoBehaviour mono = (MonoBehaviour)_source;
                GameObject go = mono?.gameObject;
                
                foreach (CustomEvent evt in dialogue.OnEndDialogueEvents)
                {
                    evt.TriggerEvent(go);
                }
            }
            
            // 남은 대화가 있을 경우 다음 대화 시작
            if (!shouldSkip && _currentDialogueData.Dialogues.Count -1 > _currentDialogueIndex)
            {
                _currentDialogueIndex++;
                StartDialogue(_currentDialogueIndex);

                return;
            }
        }
        
        Managers.UIManager.HideUI(_dialogueUIObject);
        _source.EndDialogue(_currentDialogueId,choiceId,hasNextDialogue);
        
        _currentDialogueId = -1;
        _currentDialogueData = null;
        _currentDialogueIndex = -1;
        _source = null;
    }
    
    // 대화 UI를 표시하고 현재 dialogueIndex에 해당하는 대화 표시
    private void StartDialogue(int dialogueIndex)
    {
        InitDialogueUI(dialogueIndex);
     
        if (_dialogueUIObject == null || _currentDialogueData == null ||
            !_currentDialogueData.Dialogues.IsValidIndex(_currentDialogueIndex))
        {
            return;
        }
        
        _dialogueUIObject.StartDialogue();

        Dialogue dialogue = _currentDialogueData.Dialogues[_currentDialogueIndex];
        
        MonoBehaviour mono = (MonoBehaviour)_source;
        GameObject go = mono?.gameObject;
        
        foreach (CustomEvent evt in dialogue.OnStartDialogueEvents)
        {
            evt.TriggerEvent(go);
        }

        if (dialogue.Choices.Count > 0)
        {
            foreach (Choice choice in dialogue.Choices)
            {
                _dialogueUIObject?.AddChoice(choice.Text,(() =>
                {
                    _dialogueUIObject.ClearChoices();
                    IDialogueSystemInterface source = _source;
                    EndDialogue(true,choice.ChoiceId,choice.NextDialogueId >0);
                    BeginDialogue(source,choice.NextDialogueId);
                }));
            }    
        }
    }
    
    // 대화 UI 초기화
    private void InitDialogueUI(int dialogIndex)
    {
        if (_currentDialogueData == null || !_currentDialogueData.Dialogues.IsValidIndex(dialogIndex))
        {
            return;
        }
        
        DialogueDatabase dialogueDatabase = Managers.DataManager.GetDialogueDatabase();
        
        if (dialogueDatabase != null)
        {
            _dialogueUIObject = Managers.UIManager.ShowUI<DialogueUI>(dialogueDatabase.DialogueUIPrefab);

            if (_dialogueUIObject == null)
            {
                return;
            }
            
            if (dialogIndex == 0)
            {
                _dialogueUIObject.ClearUI();
            }
            
            Dialogue dialogue = _currentDialogueData.Dialogues[dialogIndex];
            CharacterData characterData = Managers.DataManager.GetCharacterData(dialogue.SpeakerId);
            
            _dialogueUIObject.SetDialogueText(dialogue.Text);
            if (characterData != null)
            {
                if (dialogue.SpeakerId == 0)
                {
                    _dialogueUIObject.SetSpeakerName("나");
                }
                else
                {
                    _dialogueUIObject.SetSpeakerName(characterData.CharacterName);
                }
                
                _dialogueUIObject.SetSpeakerSprite(characterData.ProfileImage,dialogue.SpeakerPosition);
            }
            else
            {
                _dialogueUIObject.SetSpeakerName("None");
                _dialogueUIObject.SetSpeakerSprite(null,ESpeakerPosition.Left);
            }
        }
    }
    
    
}
