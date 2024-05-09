using AbilitySystem.Effect;
using Event;
using Inputs;

namespace AbilitySystem.Ability
{
    public class Ability_KnightUltimate : Ability_Attack
    {
        public EffectData AbilityEffect;
        public float HitCountPerAttack;
        private EffectHandle _effectHandle;
        
        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
            OwnerCharacter.PlayAnimation("Ultimate");
            EndAbilityOnAnimationEnded("Ultimate");

            if (AbilityEffect != null)
            {
                _effectHandle = OwnerASC.ApplyEffect(AbilityEffect);
            }
            
            WaitEvent("Attack", (evt) =>
            {
                float damageCoeff = evt.FloatValue;
                for (int i = 0; i < HitCountPerAttack; i++)
                {
                    Attack(OwnerCharacter.AttackPower*damageCoeff, AttackRange,AttackOffset);    
                }
            });
        }

        protected override void UpdateAbility()
        {
            base.UpdateAbility();

            if (!Managers.InputManager.GetKeyPressed(EInputAction.Skill3))
            {
                EndAbility();
            }
        }

        protected override void OnEndAbility()
        {
            base.OnEndAbility();
            
            if (_effectHandle.IsValid())
            {
                OwnerASC.RemoveEffect(_effectHandle);
            }
        }
    }
}