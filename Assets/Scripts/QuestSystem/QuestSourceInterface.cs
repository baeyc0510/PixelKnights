/*
 * Class: CLASS
 * Author: Yuchan Bae
 * Created: 2024년 8월 14일 수요일
 * Description: (Write DESCRIPTION)
 */

namespace QuestSystem
{
    public interface IQuestSourceInterface
    {
        public void OnCompleteQuest(int questId);
    }
}