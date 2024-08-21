/*
 * Class: TriggerNPC
 * Author: Yuchan Bae
 * Created: 2024년 8월 18일 일요일
 * Description: (Write DESCRIPTION)
 */

using System.Collections.Generic;
using UnityEngine;

namespace Character.NPC
{
    public class TriggerNPC : NPCBase
    {
        [SerializeField] protected List<NPCBase> NextUnlockNPC = new List<NPCBase>();
        [SerializeField] protected int TriggerDialogueID = -1;
        [SerializeField] private bool _destroyOnTriggerd = false;
        
        public override void EndDialogue(int dialogueId, int choiceId, bool hasNextDialogue)
        {
            base.EndDialogue(dialogueId, choiceId, hasNextDialogue);
            if (TriggerDialogueID != -1 && TriggerDialogueID == dialogueId)
            {
                if (NextUnlockNPC.Count>0)
                {
                    foreach (NPCBase npc in NextUnlockNPC)
                    {
                        npc?.gameObject.SetActive(true);    
                    }
                }

                if (_destroyOnTriggerd)
                {
                    Destroy(gameObject,0.1f);
                }
            }
        }
    }
}