/*
 * Class: UI_RewardPreviewSlot
 * Author: Yuchan Bae
 * Created: 2024년 8월 15일 목요일
 * Description: (Write DESCRIPTION)
 */

using System;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Quest
{
    public class UI_RewardPreviewSlot : ImageElement
    {
        [SerializeField] private Image _previewImage; 
        [SerializeField] private TextElement _amountText;

        private void Start()
        {
            if (_previewImage.sprite == null)
            {
                _previewImage.gameObject.SetActive(false);
            }
        }

        public void SetSprite(Sprite sprite)
        {
            if (sprite != null)
            {
                _previewImage.gameObject.SetActive(true);
                _previewImage.sprite = sprite;
            }
            else
            {
                _previewImage.gameObject.SetActive(false);
            }
        }

        public void SetAmount(int amount)
        {
            _amountText.Text = amount.ToString();
        }
    }
}