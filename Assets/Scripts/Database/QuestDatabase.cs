/*
 * Class: QuestDatabase
 * Author: Yuchan Bae
 * Created: 오후 2:17:40
 * Description: (Write DESCRIPTION)
 */


using QuestSystem;
using System.Collections.Generic;
using UnityEngine;

namespace Database
{
    [CreateAssetMenu(fileName = "QuestDatabase", menuName = "Database/QuestDatabase")]
    public class QuestDatabase : DatabaseScriptableObject
    {
        [SerializeField] private List<QuestData> _quests;
        public List<QuestData> Quests =>  _quests;
        
        public QuestData GetQuestDataByID(int id)
        {
            return _quests.Find(quest => quest.QuestId == id);
        }
    }
}