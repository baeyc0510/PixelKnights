/*
 * Class: Ability_EnemyAttack
 * Author: Yuchan Bae
 * Created: 2024년 4월 7일 일요일
 * Description: AI의 기본 공격 어빌리티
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
        private AIController _controller;
        public override void Init(AbilitySystemComponent ownerASC, AbilitySpec spec)
        {
            base.Init(ownerASC, spec);
            _controller = OwnerCharacter.GetController<AIController>();
        }

        protected override void OnActivateAbility()
        {
            if (_controller == null)
            {
                return;
            }

            _controller.FacingToTarget();

            
            PlayAttackAndWaitEvent(AttackAnimName);
            
            if (_waitTask != null)
            {
                StopCoroutine(_waitTask);
                _waitTask = null;
            }
            _waitTask = this.WaitSeconds(OwnerCharacter.GetAnimationLength(AttackAnimName), (() =>
            {
                _controller.CharacterState = ECharacterState.Idle;
            }));
        }

        protected override void OnEndAbility()
        {
            base.OnEndAbility();
        }

        protected override void OnCanceledAbility(SceneObject instigator)
        {
            base.OnCanceledAbility(instigator);
            Debug.Log(gameObject.name +" Canceled");
        }
    }
}