/*
 * Class: RescueNPC
 * Author: Yuchan Bae
 * Created: 2024년 8월 19일 월요일
 * Description: (Write DESCRIPTION)
 */

using QuestSystem;

namespace Character.NPC
{
    public class RescueNPC : TriggerNPC
    {
        public override void EndDialogue(int dialogueId, int choiceId, bool hasNextDialogue)
        {
            base.EndDialogue(dialogueId, choiceId, hasNextDialogue);

            if (dialogueId == TriggerDialogueID)
            {
                Managers.QuestManager.NotifyQuestEvent(new QuestNotify(EQuestConditionType.RescueNPC,CharacterId));
            }
            
            Destroy(gameObject);
        }

        public override void UpdateQuestIcon()
        {
            base.UpdateQuestIcon();
            SetNotificationActive(true);
        }
    }
}