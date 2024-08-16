/*
 * Class: QuestData
 * Author: Yuchan Bae
 * Created: 2024년 8월 14일 수요일
 * Description: (Write DESCRIPTION)
 */

using Character;
using System.Collections.Generic;
using UnityEngine;

namespace QuestSystem
{
    [System.Serializable]
    public class QuestData
    {
        [SerializeField] private int _questId;
        [SerializeField] private string _questName;
        [SerializeField] private string _questDescription;
        [SerializeField] private List<QuestCondition> _questConditions;
        [SerializeField] private List<QuestRewardItem> _rewardItems;
        [SerializeField] private int _rewardGold;
        [SerializeField] private List<int> _unlockIdsOnComplete;
        [SerializeField] private bool _autoCompleteWhenFulfill = false;
        public int QuestId => _questId;
        public string QuestName => _questName;
        public string QuestDescription => _questDescription;
        public List<QuestCondition> QuestConditions => _questConditions;
        public List<QuestRewardItem> RewardItems => _rewardItems;
        public int RewardGold => _rewardGold;
        public List<int> UnlockIdsOnComplete => _unlockIdsOnComplete;
        public bool AutoCompleteWhenFulfill => _autoCompleteWhenFulfill;
        
        public QuestInstance CreateQuestInstance(IQuestSystemInterface source)
        {
            int sourceId = -1;
            
            if (source is CharacterBase characterBase)
            {
                sourceId = characterBase.CharacterId;
            }
            else if (source is NPCBase npcBase)
            {
                sourceId = npcBase.CharacterId;
            }
            
            return new QuestInstance(sourceId, this);
        }
    }
}