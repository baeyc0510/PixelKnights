/*
 * Class: CLASS
 * Author: Yuchan Bae
 * Created: DATE
 * Description: (Write DESCRIPTION)
 */

namespace DialogueSystem
{
    public interface IDialogueSystemInterface
    {
        public void StartDialogue(int dialogueId);
        public void EndDialogue(int dialogueId,int choiceId = -1,bool hasNextDialogue = false);
    }
}