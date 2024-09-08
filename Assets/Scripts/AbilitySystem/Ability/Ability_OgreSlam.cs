/*
 * Class: Ability_OgreSlam
 * Author: Yuchan Bae
 * Created: 2024년 8월 21일 수요일
 * Description: (Write DESCRIPTION)
 */

using AbilitySystem.Effect;
using CustomEvents;
using GameplayTagSystem;
using UnityEngine;

namespace AbilitySystem.Ability
{
    public class Ability_OgreSlam : Ability_EnemyAttack
    {
        // [SerializeField] private float _stunDuration = 1.0f;
        // private EffectData _stunEffect;
        
        public override void Init(AbilityActivationInfo activationInfo)
        {
            base.Init(activationInfo);
            // _stunEffect = new EffectData();
            // _stunEffect.DurationPolicy = EEffectDurationPolicy.HasDuration;
            // _stunEffect.Duration = _stunDuration;
            // _stunEffect.TagsToGrant.AddTag(GameplayTags.Status_Debuff_Stun);
        }

        // protected override DamageResult Attack()
        // {
        //     DamageResult result = base.Attack();
        //
        //     foreach (SceneObject damagedObject in result.DamagedObjects)
        //     {
        //         if (damagedObject is IAbilitySystemInterface asi)
        //         {
        //             asi.GetAbilitySystemComponent().ApplyEffect(_stunEffect);
        //         }
        //     }
        //     
        //     return result;
        // }
    }
}