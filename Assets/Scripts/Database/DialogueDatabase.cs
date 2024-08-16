/*
 * Class: DialogueDatabase
 * Author: Yuchan Bae
 * Created: 오후 3:20:47
 * Description: (Write DESCRIPTION)
 */

using DialogueSystem;
using QuestSystem;
using System.Collections.Generic;
using UI.Dialogue;
using UnityEngine;

namespace Database
{
    [CreateAssetMenu(fileName = "DialogueDatabase", menuName = "Database/DialogueDatabase")]
    public class DialogueDatabase : DatabaseScriptableObject
    {
        public GameObject DialogueUIPrefab;
        [SerializeField] private List<DialogueData> _dialogues;

        public List<DialogueData> Dialogues => _dialogues;
        
        public DialogueData GetDialogueDataByID(int id)
        {
            return _dialogues.Find(dialogue => dialogue.DialogueId == id);
        }
    }
}