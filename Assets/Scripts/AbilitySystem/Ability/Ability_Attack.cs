/*
 * Class: Ability_Attack
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: 단순한 기본 공격 어빌리티
 */

using Character;
using CustomEvents;
using Sound;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Utils;

namespace AbilitySystem.Ability
{
    public class Ability_Attack : AbilityBase
    {
        public string AttackAnimName = "Attack1";
        public float AttackCoeff = 1.0f;
        public float AttackKnockbackForce = 1.0f;
        public float AttackRange = 1.0f;
        public Vector3 AttackOffset = new Vector3(0.5f,0.0f,0.0f);
        public CameraShakeEvent CameraShake;

#if UNITY_EDITOR
        public bool ShowAttackRange;
#endif
        public override void Init(AbilitySystemComponent ownerASC, AbilitySpec spec)
        {

            base.Init(ownerASC, spec);
        }


        private Coroutine _waitTask;
        protected override void OnActivateAbility()
        { 
            PlayAttackAndWaitEvent(AttackAnimName);
        }

        /// <summary>
        /// 애니메이션을 재생 후 애니메이션으로부터 "Attack" 이벤트 발생을 기다림
        /// </summary>
        /// <param name="attackAnimName">재생할 애니메이션 이름</param>
        protected virtual void PlayAttackAndWaitEvent(string attackAnimName)
        {
            OwnerCharacter.PlayAnimation(attackAnimName);

            WaitEvent("Attack",
                (@event => 
                {
                    Attack(AttackCoeff * OwnerCharacter.AttackPower, AttackRange, AttackOffset,AttackKnockbackForce);
                    
                }));
            if (_waitTask != null)
            {
                StopCoroutine(_waitTask);
                _waitTask = null;
            }
            _waitTask = EndAbilityOnAnimationEnded(attackAnimName);
        }

        /// <summary>
        /// OverlapCircleAll로 공격 판정
        /// </summary>
        /// <param name="attackPower">공격 데미지</param>
        /// <param name="attackRange">공격 범위(지름)</param>
        /// <param name="attackOffset">판정 시작 위치(offset)</param>
        /// <param name="knockbackForce">넉백 강도</param>
        protected virtual DamageResult Attack(float attackPower, float attackRange, Vector3 attackOffset, float knockbackForce = 1.0f)
        {
            // 공격 판정
            string targetTag = OwnerCharacter.gameObject.CompareTag("Player") ? "Enemy" : "Player";

            Vector2 offset = new Vector2(OwnerCharacter.ForwardDirection * attackOffset.x, attackOffset.y);
            Collider2D[] hitEnemies = Physics2D.OverlapCircleAll( (Vector2)OwnerCharacter.transform.position + offset, attackRange / 2,GameplayLibrary.CreatureLayer);
            DamageResult damageResult = new DamageResult();
            
            foreach (var enemy in hitEnemies)
            {
                if (enemy.gameObject.CompareTag(targetTag))
                {
                    enemy.gameObject.GetComponent<CharacterBase>()?.TakeDamage(damageResult, OwnerCharacter, attackPower,knockbackForce);
                }
            }

            if (damageResult.DamageCount > 0 && CameraShake != null)
            {
                CameraShake.TriggerEvent();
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

            return damageResult;
        }

    #if UNITY_EDITOR
        private bool _shouldShowAttackRange = false;



        private void OnDrawGizmos()
        {
            if (_shouldShowAttackRange)
            {
                Gizmos.color = Color.magenta;
                Vector3 offset = new Vector3(OwnerCharacter.ForwardDirection * AttackOffset.x, AttackOffset.y, AttackOffset.z);
                Gizmos.DrawWireSphere((OwnerCharacter.transform.position + offset),
                    AttackRange/2);
            }
        }
        
    #endif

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