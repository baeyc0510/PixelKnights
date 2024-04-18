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
        private Coroutine _waitTask = null;
        protected override void OnActivateAbility()
        {
            AIController _controller =  OwnerCharacter.GetController<AIController>();
           _controller?.FacingToTarget();

           if (_waitTask != null)
           {
               StopCoroutine(_waitTask);
               _waitTask = null;
           }
            PlayAttackAndWaitEvent(AttackAnimName);
            _waitTask = this.WaitSeconds(OwnerCharacter.GetAnimationLength(AttackAnimName), (() =>
            {
                if (_controller != null)
                {
                    _controller.CharacterState = ECharacterState.Idle;    
                }
                EndAbility();
            }));
        }
    }
}