/*
 * Class: Ability_Hurt
 * Author: Yuchan Bae
 * Created: 2024년 4월 6일 토요일
 * Description: 캐릭터 피격 이벤트를 처리하는 어빌리티
 */

using Character;
using Controller;
using Controller.AI;
using UnityEngine;
using Utils;

namespace AbilitySystem.Ability
{
    public class Ability_Hurt : AbilityBase
    {
        private Coroutine _waitTask;
        private ControllerBase _controller;
        
        public override void Init(AbilitySystemComponent ownerASC, AbilitySpec spec)
        {
            base.Init(ownerASC, spec);
            
            InstancingPolicy = EAbilityInstancingPolicy.InstancePerCharacter;
            _controller = OwnerCharacter.GetController<ControllerBase>();
        }
        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
            Debug.Log("Hurt");
            if (OwnerCharacter != null)
            {
                OwnerCharacter.PlayAnimation("Hurt");
                _waitTask = this.WaitSeconds(OwnerCharacter.GetAnimationLength("Hurt"), () =>
                {
                    EndAbility();
                });

                if (_controller is AIController aiController)
                {
                    aiController.CharacterState = ECharacterState.Idle;
                }
            }
        }

        protected override void OnEndAbility()
        {
            base.OnEndAbility();
            if (_waitTask is not null)
            {
                StopCoroutine(_waitTask);
                _waitTask = null;
            }
        }
    }
}