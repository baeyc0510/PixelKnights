/*
 * Class: Ability_Hurt
 * Author: Yuchan Bae
 * Created: 2024년 4월 6일 토요일
 * Description: (Write DESCRIPTION)
 */

using UnityEngine;
using Utils;

namespace AbilitySystem.Ability
{
    public class Ability_Hurt : AbilityBase
    {
        public override void OnGrantedAbility(AbilitySystemComponent ownerASC, AbilitySpec spec)
        {
            base.OnGrantedAbility(ownerASC, spec);
            InstancingPolicy = EAbilityInstancingPolicy.InstancePerCharacter;
        }

        private Coroutine waitTask = null; 
        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
            if (OwnerCharacter != null)
            {
                OwnerCharacter.PlayAnimation("Hurt");
                waitTask = this.WaitSeconds(OwnerCharacter.GetAnimationLength("Hurt"), () =>
                {
                    EndAbility();
                });
            }
        }

        protected override void OnEndAbility()
        {
            base.OnEndAbility();
            if (waitTask != null)
            {
                StopCoroutine(waitTask);
                waitTask = null;
            }
        }
    }
}