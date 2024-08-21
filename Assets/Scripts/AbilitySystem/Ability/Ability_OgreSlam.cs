/*
 * Class: Ability_OgreSlam
 * Author: Yuchan Bae
 * Created: 2024년 8월 21일 수요일
 * Description: (Write DESCRIPTION)
 */

using AbilitySystem.Effect;
using CustomEvents;
using UnityEngine;

namespace AbilitySystem.Ability
{
    public class Ability_OgreSlam : Ability_EnemyAttack
    {
        [SerializeField] private float _stunDuration = 1.0f;
        private EffectData _stunEffect;
        
        public override void Init(AbilitySystemComponent ownerASC, AbilitySpec spec)
        {
            base.Init(ownerASC, spec);
            _stunEffect = new EffectData();
            _stunEffect.DurationPolicy = EEffectDurationPolicy.HasDuration;
            _stunEffect.Duration = _stunDuration;
            _stunEffect.TagsToGrant.Add(EGameplayTag.Status_Debuff_Stun);
        }

        protected override DamageResult Attack(float attackPower, float attackRange, Vector3 attackOffset, float knockbackForce = 1)
        {
            DamageResult result = base.Attack(attackPower, attackRange, attackOffset, knockbackForce);

            foreach (SceneObject damagedObject in result.DamagedObjects)
            {
                if (damagedObject is IAbilitySystemInterface asi)
                {
                    asi.GetAbilitySystemComponent().ApplyEffect(_stunEffect);
                }
            }
            
            return result;
        }

        protected override void OnEndAbility()
        {
            base.OnEndAbility();
        }
    }
}