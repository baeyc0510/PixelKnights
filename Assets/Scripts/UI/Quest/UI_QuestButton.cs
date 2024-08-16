/*
 * Class: QuestButton
 * Author: Yuchan Bae
 * Created: 2024년 8월 15일 목요일
 * Description: (Write DESCRIPTION)
 */

using QuestSystem;
using System;
using UnityEngine.EventSystems;

namespace UI.Quest
{
    public class UI_QuestButton : ButtonElement
    {
        private int _questId;
        public int QuestId => _questId;

        public void InitButton(int questId, bool isCompleted = false)
        {
            _questId = questId;
            QuestData questData = Managers.DataManager.GetQuestData(questId);
            if (questData != null)
            {
                ButtonText.Text = questData.QuestName;
                if (isCompleted)
                {
                    ButtonText.Text += " (완료)";
                }
            }
            else
            {
                ButtonText.Text = "Error";
            }
        }
    }
}