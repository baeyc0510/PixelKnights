/*
 * Class: Ability_EnemyAttack
 * Author: Yuchan Bae
 * Created: 2024년 4월 7일 일요일
 * Description: AI의 기본 공격 어빌리티
 */

using Character;
using Controller.AI;
using UnityEditor.PackageManager;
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
            OwnerASC.NotifyEvent(CustomEvents.EEventNames.Attack);
            PlayAttackAndWaitEvent(AttackAnimName);
            _waitTask = this.WaitSeconds(OwnerCharacter.GetAnimationLength(AttackAnimName), (() =>
            {
                controller.CharacterState = ECharacterState.Idle;
                EndAbility();
            }));
        }
    }
}