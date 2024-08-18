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
        [SerializeField] private int _speakerId;
        [SerializeField] private ESpeakerPosition _speakerPosition;
        [SerializeField] private string _text;
        [SerializeField] private List<Choice> _choices = new List<Choice>();
        [SerializeField] private List<CustomEvent> _onStartDialogueEvents = new List<CustomEvent>();  
        [SerializeField] private List<CustomEvent> _onEndDialogueEvents = new List<CustomEvent>();
        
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
        public int ChoiceId;
        public string Text;
        public int NextDialogueId;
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