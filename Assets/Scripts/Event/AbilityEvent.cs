/*
 * Class: AbilityEvent
 * Author: Yuchan Bae
 * Created: 2024년 4월 19일 금요일
 * Description: (Write DESCRIPTION)
 */

using AbilitySystem;
using Utils.GameplayTags;

namespace Utils
{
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