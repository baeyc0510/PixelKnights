/*
 * Class: Ability_KnightRelayAttack
 * Author: Yuchan Bae
 * Created: 2024년 5월 11일 토요일
 * Description: 기사의 연속 공격(궁극기) 어빌리티
 */

using AbilitySystem.Effect;
using CustomEvents;
using Inputs;
using UnityEngine;
using static UnityEngine.ParticleSystem;

namespace AbilitySystem.Ability
{
    public class Ability_KnightRelayAttack : Ability_Attack
    {
        public Material AbilityMaterial;
        public float AbilityDuration = 5.0f;
        public int HitCountPerAttack = 3;
        public int MaxHitCount = 15;
        public float LastAttackKnockbackForce = 3.0f;
        public EffectDefinition AbilityEffect;
        public GameObject RelayAttackParticlePrefab;
        public Vector2 RelayAttackParticleOffset;
        
        
        private float _activateTime;
        private int _hitCount;
        private EffectHandle _effectHandle;
        private GameObject _particle;
        public override void Init(AbilitySystemComponent ownerASC, AbilitySpec spec)
        {
            base.Init(ownerASC, spec);
        }

        protected override void OnActivateAbility()
        {
            OwnerCharacter.PlayAnimation("RelayAttack");

            var offset = OwnerCharacter.CharacterSpriteRenderer.flipX ?
                new Vector3(-RelayAttackParticleOffset.x, RelayAttackParticleOffset.y, 0)
                : (Vector3)RelayAttackParticleOffset;
            _particle = Instantiate(RelayAttackParticlePrefab, OwnerASC.transform.position + offset, Quaternion.identity);
            _particle.GetComponent<SpriteRenderer>().flipX = !OwnerCharacter.CharacterSpriteRenderer.flipX;

            if (AbilityMaterial != null)
            {
                OwnerCharacter.CharacterSpriteRenderer.material = AbilityMaterial;
            }
            
            _activateTime = Time.time;
            
            if (AbilityEffect != null)
            {
                _effectHandle = OwnerASC.ApplyEffect(AbilityEffect.Data);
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

            Destroy(_particle);

            OwnerCharacter.CharacterSpriteRenderer.material = OwnerCharacter.OriginalMaterial;
            
            if (_effectHandle.IsValid())
            {
                OwnerASC.RemoveEffect(_effectHandle);
            }
            
            OwnerCharacter.PlayAnimation("Idle");
        }
    }
}