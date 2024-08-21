/*
 * Class: NPCTypes
 * Author: Yuchan Bae
 * Created: 2024년 8월 14일 수요일
 * Description: (Write DESCRIPTION)
 */

using System;
using System.Collections.Generic;

namespace Character.NPC
{
    public enum ENPCQuestState
    {
        Locked,
        Unlocked,
        InProgress,
        Completed,
        Finished
    }

    [Serializable]
    public class NPCQuest
    {
        public int QuestId = -1;
        public ENPCQuestState QuestState;
        public int StartQuestDialogueId = -1;
        public int CompleteQuestDialogueId = -1;
        public int StartChoiceId = -1;
        public int CompleteChoiceId = -1;
        private bool _chosen = false;

        public bool Chosen
        {
            get
            {
                return _chosen;
            }
            set
            {
                _chosen = value;
            }
        }
    }

    [Serializable]
    public struct ChatContent
    {
        public string Content;
    }
    [Serializable]
    public class NPCChat
    {
        public int ChatId = -1;
        public List<ChatContent> Contents = new List<ChatContent>();
    }
    
    [Serializable]
    public class NPCSaveData : SaveBase
    {
        public List<NPCQuest> QuestList = new List<NPCQuest>();
        public int CurrentChatId = -1;
    }
}