/*
 * Class: Ability_Hurt
 * Author: Yuchan Bae
 * Created: 2024년 4월 6일 토요일
 * Description: 캐릭터 피격 이벤트를 처리하는 어빌리티
 */

using UnityEngine;
using Utils;

namespace AbilitySystem.Ability
{
    public class Ability_Hurt : AbilityBase
    {
        public override void OnGrantedAbility(AbilitySystemComponent ownerASC, AbilitySpec spec, AbilityActivationInfo activationInfo)
        {
            base.OnGrantedAbility(ownerASC, spec, activationInfo);
            InstancingPolicy = EAbilityInstancingPolicy.InstancePerCharacter;
        }

        private Coroutine _waitTask = null; 
        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
            if (OwnerCharacter != null)
            {
                OwnerCharacter.PlayAnimation("Hurt");
                _waitTask = this.WaitSeconds(OwnerCharacter.GetAnimationLength("Hurt"), () =>
                {
                    EndAbility();
                });
            }
        }

        protected override void OnEndAbility()
        {
            base.OnEndAbility();
            if (_waitTask != null)
            {
                StopCoroutine(_waitTask);
                _waitTask = null;
            }
        }
    }
}