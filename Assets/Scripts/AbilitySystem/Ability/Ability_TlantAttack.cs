/*
 * Class: Ability_TlantAttack
 * Author: Yuchan Bae
 * Created: 2024년 6월 1일 토요일
 * Description: Tlant캐릭터 공격 어빌리티
 */

using Character;
using Controller.AI;
using CustomEvents;
using Projectile;
using System;
using UnityEngine;
using Utils;

namespace AbilitySystem.Ability
{
    public class Ability_TlantAttack : AbilityBase
    {
        public string AttackFarAnimName = "Attack1";
        public string AttackCloseAnimName = "Attack2";
        
        public GameObject ProjectilePrefab;
        public Vector2 AttackOffset;
        public float AttackCoeff = 1.0f;
        public float AttackKnockbackForce = 0.5f;

        private TlantController _controller;
        private Coroutine _waitTask;
        
        public override void Init(AbilityActivationInfo activationInfo)
        {
            base.Init(activationInfo);
            _controller = OwnerCharacter.GetController<TlantController>();
        }
        
        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
            
            if (_controller == null)
            {
                Debug.Log("Invalid Controller");
                EndAbility();
            }

            var bounds = OwnerCharacter.CharacterCollider.bounds;
            float minX = bounds.min.x;
            float maxX = bounds.max.x;
            float maxY = bounds.max.y;

            Vector3 targetPos = _controller.FollowTarget.transform.position;

            bool isClose = targetPos.x > minX && targetPos.x < maxX && targetPos.y < maxY;
            string attackAnimName = isClose ? AttackCloseAnimName : AttackFarAnimName;
            
            OwnerCharacter.PlayAnimation(attackAnimName);
            _waitTask = this.WaitSeconds(OwnerCharacter.GetAnimationLength(attackAnimName), (() =>
            {
                _controller.CharacterState = ECharacterState.Idle;
                EndAbility();
            }));
            
            WaitEvent(EAnimationEvent.Attack,(evt =>
            {
                _controller.FacingToTarget();
                targetPos = _controller.FollowTarget.transform.position;
                
                Vector2 from;
                if (isClose)
                {
                    from = bounds.center + new Vector3(OwnerCharacter.ForwardDirection*0.1f,-0.1f,0.0f);
                }
                else
                {
                    from = new Vector2(OwnerCharacter.ForwardDirection * AttackOffset.x,AttackOffset.y)  + (Vector2)OwnerCharacter.transform.position;    
                }

                Vector2 to;
                
                if (OwnerCharacter.IsAnimPlaying(AttackCloseAnimName))
                {
                    to.x = Mathf.Clamp(targetPos.x, minX, maxX);
                    to.y = bounds.min.y;
                }
                else
                {
                    to = targetPos;
                }
                
                Vector2 direction = to - from;
                direction.x = Mathf.Abs(direction.x)*OwnerCharacter.ForwardDirection;
                
                ProjectileComponent projectile = GameplayLibrary.SpawnProjectile(ProjectilePrefab, from, direction.normalized);
                if (projectile != null)
                {
                    projectile.OnTriggerEnter += GiveDamage;
                }
            }));
        }

        private void GiveDamage(ProjectileComponent source, Collider2D other)
        {
            float attackPower = AttackCoeff * OwnerCharacter.AttackPower;
            
            if (other.CompareTag("Player"))
            {
                source.VFX.ChangeAnimState("Hit");
                source.WaitSeconds(source.VFX.VFXAnimator.GetAnimLength("Hit"), (() =>
                {
                    Destroy(source.gameObject);
                }));
                DamageResult result = new DamageResult();
                other.gameObject.GetComponent<CharacterBase>()?.TakeDamage(result,OwnerCharacter,attackPower,AttackKnockbackForce);
                source.LaunchSpeed = 0.0f;
                source.Collider.enabled = false;
            }
            
            if (other.gameObject.layer == LayerMask.NameToLayer("Ground") || other.CompareTag("Ground"))
            {
                source.VFX.ChangeAnimState("Hit");
                source.WaitSeconds(source.VFX.VFXAnimator.GetAnimLength("Hit"), (() =>
                {
                    Destroy(source.gameObject);
                }));
                
                source.LaunchSpeed = 0.0f;
                source.Collider.enabled = false;
            }
        }
    }
}