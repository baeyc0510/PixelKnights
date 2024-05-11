using AbilitySystem.Effect;
using Character;
using Event;
using Inputs;
using UnityEngine;
using Utils;

namespace AbilitySystem.Ability
{
    public class Ability_KnightRelayAttack : Ability_Attack
    {
        public float AbilityDuration = 5.0f;
        public int HitCountPerAttack = 3;
        public int MaxHitCount = 15;
        public float LastAttackKnockbackForce = 3.0f;
        public EffectData AbilityEffect;

        private float _activateTime;
        private int _hitCount;
        private EffectHandle _effectHandle;
        
        protected override void OnActivateAbility()
        {
            OwnerCharacter.PlayAnimation("RelayAttack");
            _activateTime = Time.time;
            
            if (AbilityEffect != null)
            {
                _effectHandle = OwnerASC.ApplyEffect(AbilityEffect);
            }
            
            WaitEvent("Attack", (evt) =>
            {
                for (int i = 0; i < HitCountPerAttack; i++)
                {
                    if (++_hitCount == MaxHitCount)
                    {
                        Attack(OwnerCharacter.AttackPower*AttackCoeff, AttackRange,AttackOffset,LastAttackKnockbackForce);
                        EndAbility();
                        break;
                    }
                    
                    Attack(OwnerCharacter.AttackPower*AttackCoeff, AttackRange,AttackOffset,AttackKnockbackForce);
                }
            });
        }

        protected override void UpdateAbility()
        {
            base.UpdateAbility();

            if (Time.time > _activateTime + AbilityDuration)
            {
                EndAbility();
            }
            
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
            
            OwnerCharacter.PlayAnimation("Idle");
        }
    }
}