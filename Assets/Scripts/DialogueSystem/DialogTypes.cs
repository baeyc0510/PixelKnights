/*
 * Class: DialogTypes
 * Author: Yuchan Bae
 * Created: 2024년 8월 13일 화요일
 * Description: (Write DESCRIPTION)
 */

using CustomEvents;
using System.Collections.Generic;
using UnityEngine;

namespace DialogueSystem
{
    public enum ESpeakerPosition
    {
        Left,
        Right
    }
    [System.Serializable]
    public class Dialogue
    {
        [SerializeField] private int _dialogueIndex;
        [SerializeField] private int _speakerId;
        [SerializeField] private ESpeakerPosition _speakerPosition;
        [SerializeField] private string _text;
        [SerializeField] private List<Choice> _choices;
        [SerializeField] private List<CustomEvent> _onStartDialogueEvents;  
        [SerializeField] private List<CustomEvent> _onEndDialogueEvents;
        
        public int DialogueIndex => _dialogueIndex;
        public int SpeakerId => _speakerId;
        public ESpeakerPosition SpeakerPosition => _speakerPosition;
        public string Text => _text;
        public List<Choice> Choices => _choices;
        public List<CustomEvent> OnStartDialogueEvents => _onStartDialogueEvents;
        public List<CustomEvent> OnEndDialogueEvents => _onEndDialogueEvents;
    }

    [System.Serializable]
    public class Choice
    {
        public string text;
        public int nextDialogueId; // 다음 대화로 넘어가는 ID
    }

    [System.Serializable]
    public class DialogueData
    {
        [SerializeField] private string _dialogueName;
        [SerializeField] private int _dialogueId; 
        [SerializeField] private List<Dialogue> _dialogues;

        public string DialogueName => _dialogueName;
        public int DialogueId => _dialogueId;
        public List<Dialogue> Dialogues => _dialogues;
    }
}