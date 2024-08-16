/*
 * Class: IDialogueUIInterface
 * Author: Yuchan Bae
 * Created: 2024년 8월 13일 화요일
 * Description: (Write DESCRIPTION)
 */

namespace DialogueSystem
{
    public interface IDialogueUIInterface
    {
        void SetSpeakerName(string name);
        void SetDialogueText(string text);
        void ClearChoices();
        void AddChoice(string choiceText, UnityEngine.Events.UnityAction onClickAction);
        void StartDialogue();
        void EndDialogue();
    }
}