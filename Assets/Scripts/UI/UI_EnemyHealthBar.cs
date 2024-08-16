/*
 * Class: UI_EnemyHealthBar
 * Author: Yuchan Bae
 * Created: 2024년 3월 30일 일요일
 * Description: 몬스터의 데미지 표시를 위한 UI
 */

using UnityEngine;

namespace UI
{
    public class UI_EnemyHealthBar : UIBase
    {
        private RectTransform _healthBarTransform;
        public float CurrentValue;
        public float MaxValue;
        public float CurrentRatio;
        protected override void Awake()
        {
            base.Awake();
            _healthBarTransform = GetComponent<RectTransform>();
        }
    
        void LateUpdate()
        {
            if (MaxValue > 0)
            {
                CurrentRatio = CurrentValue / MaxValue;
            }
            _healthBarTransform.localScale = new Vector3(CurrentRatio, 1, 1);
        }
    }
}
