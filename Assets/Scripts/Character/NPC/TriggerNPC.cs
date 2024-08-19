/*
 * Class: TriggerNPC
 * Author: Yuchan Bae
 * Created: 2024년 8월 18일 일요일
 * Description: (Write DESCRIPTION)
 */

using UnityEngine;

namespace Character.NPC
{
    public class TriggerNPC : NPCBase
    {
        [SerializeField] protected NPCBase NextUnlockNPC;
        [SerializeField] protected int TriggerDialogueID = -1;

        public override void EndDialogue(int dialogueId, int choiceId, bool hasNextDialogue)
        {
            base.EndDialogue(dialogueId, choiceId, hasNextDialogue);
            if (TriggerDialogueID != -1 && TriggerDialogueID == dialogueId)
            {
                if (NextUnlockNPC != null)
                {
                    NextUnlockNPC.gameObject.SetActive(true);
                }
            }
        }
    }
}