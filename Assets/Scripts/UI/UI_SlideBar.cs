/*
 * Class: UI_SlideBar
 * Author: Yuchan Bae
 * Created: 2024년 4월 1일 월요일
 * Description: 체력바 등의 UI를 위한 SlideBar 클래스
 */

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class UI_SlideBar : UIBase
    {
        private Image _image;
        [SerializeField] private TMP_Text valueText;

        private float _currentValue;
        private float _maxValue;

        public float CurrentValue
        {
            get => _currentValue;
            set
            {
                _currentValue = value;
                if (valueText != null)
                {
                    valueText.text = $"{(int)_currentValue}/{(int)_maxValue}";
                }
            }
        }

        public float MaxValue
        {
            get => _maxValue;
            set
            {
                _maxValue = value;
                if (valueText != null)
                {
                    valueText.text = $"{(int)_currentValue}/{(int)_maxValue}";
                }
            }
        }
        public float CurrentRatio { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            _image = GetComponent<Image>();
        }

        private void LateUpdate()
        {
            if (MaxValue > 0f)
            {
                CurrentRatio = CurrentValue / MaxValue;
            }
        
            _image.fillAmount = CurrentRatio;
        }
    }
}
