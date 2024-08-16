/*
 * Class: Manager_Dialogue
 * Author: Yuchan Bae
 * Created: 2024년 8월 13일 화요일
 * Description: (Write DESCRIPTION)
 */


using Character;
using CustomEvents;
using Database;
using DialogueSystem;
using UI.Dialogue;
using Utils;

public class Manager_Dialogue
{
    private IDialogueSystemInterface _target;
    private int _currentDialogueId;
    private DialogueData _currentDialogueData;
    private DialogueUI _dialogueUIObject;
    private int _currentDialogueIndex;
    
    
    public bool IsInConversation => _currentDialogueId > -1;

    public void BeginDialogue(IDialogueSystemInterface target, int dialogueId)
    {
        _currentDialogueData = Managers.DataManager.GetDialogueData(dialogueId);
        
        if (_currentDialogueData != null)
        {
            _target = target;
            _currentDialogueId = _currentDialogueData.DialogueId;
            _currentDialogueIndex = 0;
            StartDialogue(_currentDialogueIndex);
        }
    }

    public void EndDialogue()
    {
        if (_currentDialogueData != null)
        {
            if (_currentDialogueData.Dialogues.IsValidIndex(_currentDialogueIndex))
            {
                foreach (CustomEvent evt in _currentDialogueData.Dialogues[_currentDialogueIndex].OnEndDialogueEvents)
                {
                    evt.TriggerEvent();
                }
            }
            
            if (_currentDialogueData.Dialogues.Count -1 > _currentDialogueIndex)
            {
                _currentDialogueIndex++;
                StartDialogue(_currentDialogueIndex);

                return;
            }
        }
        
        Managers.UIManager.HideUI(_dialogueUIObject);
        _target.EndDialogue(_currentDialogueId);
        
        _currentDialogueId = -1;
        _currentDialogueData = null;
        _currentDialogueIndex = -1;
        _target = null;
    }
    
    private void StartDialogue(int dialogIndex)
    {
        InitDialogueUI(dialogIndex);
     
        if (_dialogueUIObject == null || _currentDialogueData == null ||
            !_currentDialogueData.Dialogues.IsValidIndex(_currentDialogueIndex))
        {
            return;
        }
        
        _dialogueUIObject.StartDialogue();

        foreach (CustomEvent evt in _currentDialogueData.Dialogues[_currentDialogueIndex].OnStartDialogueEvents)
        {
            evt.TriggerEvent();
        }
    }
    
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
        }
    }
    
    
}
