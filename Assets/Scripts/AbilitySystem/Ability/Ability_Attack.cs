/*
 * Class: Ability_Attack
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: (Write DESCRIPTION)
 */

using System;
using Character;
using UnityEngine;
using Utils;

namespace AbilitySystem.Ability
{
    public class Ability_Attack : AbilityBase
    {
        public string AttackAnimName = "Attack1";
        public float AttackCoeff = 1.0f;
        public float AttackRange = 1.0f;
        public Vector3 AttackOffset = new Vector3(0.5f,0.0f,0.0f);

    #if UNITY_EDITOR
        public bool ShowAttackRange = false;
    #endif
        
        private Coroutine _waitTask = null;
        protected override void OnActivateAbility()
        { 
            PlayAttackAndWaitEvent(AttackAnimName);
            if (_waitTask != null)
            {
                StopCoroutine(_waitTask);
                _waitTask = null;
            }
            _waitTask = EndAbilityOnAnimationEnded(AttackAnimName);
        }

        protected virtual void PlayAttackAndWaitEvent(string attackAnimName)
        {
            OwnerCharacter.PlayAnimation(attackAnimName);
            WaitEvent("Attack",
                (@event => { Attack(AttackCoeff * OwnerCharacter.AttackPower, AttackRange, AttackOffset); }));
            WaitEvent("End Attack",(@event => {EndAbility();}));
        }

        protected virtual void Attack(float attackPower, float attackRange, Vector3 attackOffset)
        {
            // 공격 판정
            string targetTag = OwnerCharacter.gameObject.CompareTag("Player") ? "Enemy" : "Player";
            
            Collider2D[] hitEnemies = Physics2D.OverlapCircleAll( OwnerCharacter.transform.position + OwnerCharacter.ForwardDirection*attackOffset, attackRange / 2,GameplayLibrary.CreatureLayer);

            foreach (var enemy in hitEnemies)
            {
                if (enemy.gameObject.CompareTag(targetTag))
                {
                    enemy.gameObject.GetComponent<CharacterBase>()?.TakeDamage(OwnerCharacter, attackPower);
                }
            }
            
        #if UNITY_EDITOR
            if (ShowAttackRange)
            {
                _shouldShowAttackRange = true;
                this.WaitSeconds(1f, () =>
                {
                    _shouldShowAttackRange = false;
                });
            }
        #endif
        }

    #if UNITY_EDITOR
        private bool _shouldShowAttackRange = false;
        private void OnDrawGizmos()
        {
            if (_shouldShowAttackRange)
            {
                Gizmos.color = Color.magenta;
                Gizmos.DrawWireSphere((OwnerCharacter.transform.position + OwnerCharacter.ForwardDirection * AttackOffset),
                    AttackRange/2);    
            }
        }
        
    #endif
    }
}