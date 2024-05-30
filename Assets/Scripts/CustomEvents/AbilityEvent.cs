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
    [CreateAssetMenu(fileName = "AbilityEvent", menuName = "Events/Ability")]
    public class AbilityEvent : CustomEvent
    {
        public EAbilityNotifyType NotifyType = EAbilityNotifyType.OnActivate;
        public GameplayTagContainer AbilityTags = new GameplayTagContainer();
        public GameplayTagContainer BlockAbilityTags = new GameplayTagContainer();
        public GameplayTagContainer CancelAbilityTags = new GameplayTagContainer();

        protected override void OnEnable()
        {
            base.OnEnable();
            SetEventName(EEventNames.AbilityNotify);
        }
    }
}