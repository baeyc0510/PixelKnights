/*
 * Class: UI_RewardPreviewSlot
 * Author: Yuchan Bae
 * Created: 2024년 8월 15일 목요일
 * Description: (Write DESCRIPTION)
 */

using UnityEngine;

namespace UI.Quest
{
    public class UI_RewardPreviewSlot : ImageElement
    {
        [SerializeField] private TextElement _amountText;

        public void SetSprite(Sprite sprite)
        {
            Sprite = sprite;
        }

        public void SetAmount(int amount)
        {
            _amountText.Text = amount.ToString();
        }
    }
}