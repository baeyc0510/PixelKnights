/*
 * Class: Ability_Dash
 * Author: Yuchan Bae
 * Created: 2024년 5월 11일 토요일
 * Description: Dash 어빌리티 (전방으로 빠르게 이동)
 */

using Character;
using CustomEvents;
using Inputs;
using Scene;
using UnityEngine;
using Utils;

namespace AbilitySystem.Ability
{
    public class Ability_Dash : AbilityBase
    {
        public float DashDistance = 5.0f;
        public float DashSpeed = 30.0f;
        [Tooltip("Damage = DamageCoeff x Character Atk power")]
        public float DashDamageCoeff = 0.5f;
        [Header("DashParticle")]
        public GameObject DashParticlePrefab;
        public Vector2 DashParticleOffset;

        public Material DashMaterial;
        
        private float _velocity = 0.0f;
        private Vector3 _startPosition;
        private float _startTime;
        private float _dashAnimationLength;
        private bool _didAttack;
        
        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
            
            OwnerCharacter.PlayAnimation("Dash");
            ReserveEndWithAnimation("Dash");

            if (DashMaterial != null)
            {
                OwnerCharacter.CharacterSpriteRenderer.material = DashMaterial;    
            }
            
            Vector2 velocity = OwnerCharacter.CharacterRigidbody.velocity;
            OwnerCharacter.CharacterRigidbody.velocity = new Vector2(0.0f, velocity.y);

            _startPosition = OwnerCharacter.transform.position;
            _startTime = Time.time;
            
            _dashAnimationLength = OwnerCharacter.GetAnimationLength("Dash");
            
            // var co = (Managers.Gameplay.GetCurrentScene() as PlayScene).BlinkCo();
            // Managers.Gameplay.StartCoroutine(co);

            var offset = OwnerCharacter.CharacterSpriteRenderer.flipX ? 
                new Vector3(-DashParticleOffset.x, DashParticleOffset.y, 0)
                : (Vector3)DashParticleOffset;
            var sr = Instantiate(DashParticlePrefab, OwnerASC.transform.position + offset, Quaternion.identity)
                .GetComponent<SpriteRenderer>();

            sr.flipX = !OwnerCharacter.CharacterSpriteRenderer.flipX;

            if (_dashAnimationLength > 0.0f)
            {
                float direciton = OwnerCharacter.ForwardDirection > 0.0f ? 1.0f : -1.0f;
                _velocity = direciton * DashSpeed;
            }
            
            WaitEvent(EAnimationEvent.Attack, (evt) =>
            {
                _didAttack = true;
            });
        }

        protected override void UpdateAbility()
        {
            base.UpdateAbility();

            if (Managers.InputManager.GetKeyDown(EInputAction.CancelAbility))
            {
                EndAbility();
            }
            else if (Mathf.Abs(_startPosition.x - OwnerCharacter.transform.position.x) < DashDistance)
            {
                OwnerCharacter.CharacterRigidbody.velocity = new Vector2(_velocity, 0.0f);
            }
            else
            {
                _didAttack = true;
                EndAbility();
            }
        }

        protected override void OnEndAbility()
        {
            base.OnEndAbility();

            OwnerCharacter.CharacterSpriteRenderer.material = OwnerCharacter.OriginalMaterial;
            
            Vector2 velocity = OwnerCharacter.CharacterRigidbody.velocity;
            OwnerCharacter.CharacterRigidbody.velocity = new Vector2(0.0f, velocity.y);

            if (_didAttack)
            {
                Vector3 endPosition = OwnerCharacter.transform.position;
                float distance = Vector2.Distance(_startPosition, endPosition);
                Vector2 direction = endPosition - _startPosition;
            
                // Raycast를 사용하여 두 점 사이에 있는 적 검출
                RaycastHit2D[] hits = Physics2D.RaycastAll(_startPosition, direction.normalized, distance, GameplayLibrary.CreatureLayer);
            
                if (hits.Length > 0)
                {
                    foreach (RaycastHit2D hit in hits)
                    {
                        GameObject enemy = hit.collider.gameObject;
                    
                        if (enemy.CompareTag("Enemy"))
                        {
                            enemy.GetComponent<CharacterBase>()?.TakeDamage(new DamageResult(), OwnerCharacter, OwnerCharacter.AttackPower * DashDamageCoeff);
                        }
                    }
                }
            }

            // Dash 시간의 절반 이전에 캔슬한 경우 쿨타임 감소
            if ((Time.time - _startTime) < _dashAnimationLength * 0.5f)
            {
                ReduceCoolTime();
            }

            _didAttack = false;
        }

        private void ReduceCoolTime()
        {
            OwnerASC.GetActivationInfo(SpecHandle).CoolTimeRemaining *= 0.5f;
        }
    }
}