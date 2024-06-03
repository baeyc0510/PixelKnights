/*
 * Class: Ability_Attack
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: 단순한 기본 공격 어빌리티
 */

using Character;
using CustomEvents;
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
        [field:SerializeField] public AudioClip PlayClip { get; set; }
        [field:SerializeField] public AudioClip HitClip { get; set; }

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

            if (_waitTask != null)
            {
                StopCoroutine(_waitTask);
                _waitTask = null;
            }
            _waitTask = EndAbilityOnAnimationEnded(AttackAnimName);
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
        }

        /// <summary>
        /// OverlapCircleAll로 공격 판정
        /// </summary>
        /// <param name="attackPower">공격 데미지</param>
        /// <param name="attackRange">공격 범위(지름)</param>
        /// <param name="attackOffset">판정 시작 위치(offset)</param>
        /// <param name="knockbackForce">넉백 강도</param>
        protected virtual void Attack(float attackPower, float attackRange, Vector3 attackOffset, float knockbackForce = 1.0f)
        {
            // 공격 판정
            string targetTag = OwnerCharacter.gameObject.CompareTag("Player") ? "Enemy" : "Player";
            
            Collider2D[] hitEnemies = Physics2D.OverlapCircleAll( OwnerCharacter.transform.position + OwnerCharacter.ForwardDirection*attackOffset, attackRange / 2,GameplayLibrary.CreatureLayer);
            HitResult hitResult = new HitResult();

            if(!hitEnemies.Any(x=> x.CompareTag(targetTag)))
            {

                Managers.SoundManager.PlaySound(PlayClip, ESoundType.SFX, "", false);

            }
            else
            {

                Managers.SoundManager.PlaySound(HitClip, ESoundType.SFX, "", false);

            }

            foreach (var enemy in hitEnemies)
            {
                if (enemy.gameObject.CompareTag(targetTag))
                {
                    enemy.gameObject.GetComponent<CharacterBase>()?.TakeDamage(hitResult, OwnerCharacter, attackPower,knockbackForce);
                }
            }

            if (hitResult.HitCount > 0 && CameraShake != null)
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