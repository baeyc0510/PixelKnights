using AbilitySystem.Effect;
using Event;
using UnityEngine;

namespace AbilitySystem.Ability
{
    public class Ability_Parry : AbilityBase
    {
        public float ParryingDuration = 0.1f;
        public EffectData ParryEffect;
        
        private float _parryStartTime;
        private EffectHandle _parryEffectHandle;
        
        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
            OwnerCharacter.PlayAnimation("Guard");
            EndAbilityOnAnimationEnded("Guard");
            
            WaitEvent("Parry", (evt) =>
            {
                _parryStartTime = Time.time;
            });
            WaitEvent(EEventNames.Hit, (evt) =>
            {
                if (Time.time <= _parryStartTime + ParryingDuration)
                {
                    Parry();
                }
            });
        }

        private void Parry()
        {
            if (ParryEffect != null)
            {
                OwnerASC.ApplyEffect(ParryEffect);
            }
        }

        private void EndParry()
        {
            if (_parryEffectHandle.IsValid())
            {
                OwnerASC.RemoveEffect(_parryEffectHandle);    
            }
        }

        protected override void OnEndAbility()
        {
            base.OnEndAbility();
            EndParry();
        }
    }
}