/*
 * Class: AbilityEvent
 * Author: Yuchan Bae
 * Created: 2024년 4월 19일 금요일
 * Description: 어빌리티와 관련된 커스텀 이벤트 오브젝트
 */

using AbilitySystem;
using UnityEngine;
using Utils.GameplayTags;

namespace CustomEvents
{
    public class AbilityEvent : CustomEvent
    {
        private EEventNames _eventType = EEventNames.OnActivateAbility;

        public EEventNames EventType
        {
            get
            {
                return _eventType;
            }
            set
            {
                if (value == EEventNames.OnActivateAbility ||
                    value == EEventNames.OnCancelAbility ||
                    value == EEventNames.OnEndAbility)
                {
                    _eventType = value;
                    SetEventName(_eventType);
                }
                else
                {
                    _eventType = EEventNames.None;
                    Debug.Log("Invalid Type");
                }
            }
        }
        public GameplayTagContainer AbilityTags = new GameplayTagContainer();
        public GameplayTagContainer BlockAbilityTags = new GameplayTagContainer();
        public GameplayTagContainer CancelAbilityTags = new GameplayTagContainer();

        protected override void OnEnable()
        {
            base.OnEnable();
            SetEventName(EventType);
        }
    }
}