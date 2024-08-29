/*
 * Class: Ability_Stun
 * Author: Yuchan Bae
 * Created: 2024년 8월 22일 목요일
 * Description: (Write DESCRIPTION)
 */

using GameplayTagSystem;
using UnityEngine;

namespace AbilitySystem.Ability
{
    public class Ability_Stun : AbilityBase
    {
        private Animator _conditionAnimator;

        public override void Init(AbilityActivationInfo activationInfo)
        {
            base.Init(activationInfo);
            _conditionAnimator = OwnerCharacter.ConditionAnimator;
        }

        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();

            if (_conditionAnimator != null)
            {
                _conditionAnimator.gameObject.SetActive(true);
                _conditionAnimator.Play("Stun");
            }
        }

        protected override void UpdateAbility()
        {
            base.UpdateAbility();
            if (!OwnerASC.HasTag(GameplayTags.Status_Debuff_Stun))
            {
                EndAbility();
            }
        }

        protected override void OnEndAbility()
        {
            base.OnEndAbility();
            if (_conditionAnimator != null)
            {
                _conditionAnimator.gameObject.SetActive(false);
            }
        }
    }
}