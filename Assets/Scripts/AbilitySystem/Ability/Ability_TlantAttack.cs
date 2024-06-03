/*
 * Class: Ability_TlantAttack
 * Author: Yuchan Bae
 * Created: 2024년 6월 1일 토요일
 * Description: (Write DESCRIPTION)
 */

using Character;
using Controller.AI;
using CustomEvents;
using Projectile;
using UnityEngine;
using Utils;

namespace AbilitySystem.Ability
{
    public class Ability_TlantAttack : AbilityBase
    {
        public string AttackAnimName = "Attack";
        public GameObject ProjectilePrefab;
        public Vector2 AttackOffset;
        public float AttackCoeff = 1.0f;
        public float AttackKnockbackForce = 0.5f;

        private TlantController _controller;
        private Coroutine _waitTask;
        
        public override void Init(AbilitySystemComponent ownerASC, AbilitySpec spec)
        {
            base.Init(ownerASC, spec);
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
            
            OwnerCharacter.PlayAnimation(AttackAnimName);
            _waitTask = this.WaitSeconds(OwnerCharacter.GetAnimationLength(AttackAnimName), (() =>
            {
                _controller.CharacterState = ECharacterState.Idle;
                EndAbility();
            }));
            
            WaitEvent("Attack",(evt =>
            {
                _controller.FacingToTarget();
                
                Vector2 from = new Vector2(OwnerCharacter.ForwardDirection * AttackOffset.x,AttackOffset.y)  + (Vector2)OwnerCharacter.transform.position;
                Vector2 to = _controller.Target.transform.position;
                Vector2 direction = to - from;

                ProjectileComponent projectile = GameplayLibrary.SpawnProjectile(ProjectilePrefab, from, direction.normalized);
                if (projectile != null)
                {
                    projectile.OnTriggerEnter += GiveDamage;
                    projectile.SetTarget(_controller.Target.transform);
                }
            }));
        }

        private void GiveDamage(ProjectileComponent source, Collider2D other)
        {
            float attackPower = AttackCoeff * OwnerCharacter.AttackPower;
            
            if (other.CompareTag("Player"))
            {
                source.VFX.ChangeAnimState("Hit",true);
                HitResult hitResult = new HitResult();
                other.gameObject.GetComponent<CharacterBase>()?.TakeDamage(hitResult,OwnerCharacter,attackPower,AttackKnockbackForce);
                source.LaunchSpeed = 0.0f;
                source.Collider.enabled = false;
            }

            if (other.gameObject.layer == LayerMask.NameToLayer("Ground") || other.CompareTag("Ground"))
            {
                source.VFX.ChangeAnimState("Hit",true);
            }
        }
    }
}