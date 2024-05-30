/*
 * Class: Ability_KnightRelayAttack
 * Author: Yuchan Bae
 * Created: 2024년 5월 11일 토요일
 * Description: 기사의 연속 공격(궁극기) 어빌리티
 */

using AbilitySystem.Effect;
using CustomEvents;
using Inputs;
using UnityEditor.PackageManager;
using UnityEngine;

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
        private CustomEvent _event;

        public override void Init(AbilitySystemComponent ownerASC, AbilitySpec spec)
        {

            base.Init(ownerASC, spec);
            _event = Instantiate(Managers.AssetManager.GetLoadedAsset<CustomEvent>(AddressTable.EmptyEvent));
        }

        protected override void OnActivateAbility()
        {
            OwnerCharacter.PlayAnimation("RelayAttack");
            _activateTime = Time.time;
            
            if (AbilityEffect != null)
            {
                _effectHandle = OwnerASC.ApplyEffect(AbilityEffect);
            }

            _event.StringValue = "Relay";
            OwnerASC.NotifyEvent(EEventNames.Attack, _event);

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

            _event.StringValue = "EndRelay";
            OwnerASC.NotifyEvent(EEventNames.Attack, _event);

            OwnerCharacter.PlayAnimation("Idle");
        }
    }
}