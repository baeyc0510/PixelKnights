/*
 * Class: Ability_EnemyAttack
 * Author: Yuchan Bae
 * Created: 2024년 4월 7일 일요일
 * Description: (Write DESCRIPTION)
 */

using Character;
using Controller.AI;
using UnityEngine;
using Utils;

namespace AbilitySystem.Ability
{
    public class Ability_EnemyAttack : Ability_Attack
    {
        private Coroutine _waitTask;
        protected override void OnActivateAbility()
        {
            if (!OwnerCharacter.TryGetComponent(out AIController controller))
            {
                return;
            }
            
           controller.FacingToTarget();

           if (_waitTask is not null)
           {
               StopCoroutine(_waitTask);
               _waitTask = null;
           }
            PlayAttackAndWaitEvent(AttackAnimName);
            _waitTask = this.WaitSeconds(OwnerCharacter.GetAnimationLength(AttackAnimName), (() =>
            {
                if (controller is not null)
                {
                    controller.CharacterState = ECharacterState.Idle;    
                }
                EndAbility();
            }));
        }
    }
}