/*
 * Class: UI_SlideBar
 * Author: Yuchan Bae
 * Created: 2024년 4월 1일 월요일
 * Description: 체력바 등의 UI를 위한 SlideBar 클래스
 */

using UnityEngine.UI;

namespace UI
{
    public class UI_SlideBar : UIBase
    {
        private Image _image;
    
        public float CurrentValue = 0f;
        public float MaxValue = 0f;
        public float CurrentRatio = 0f;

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
