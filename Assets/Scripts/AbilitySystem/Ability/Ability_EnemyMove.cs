/*
 * Class: Ability_EnemyMove
 * Author: Yuchan Bae
 * Created: 2024년 4월 6일 토요일
 * Description: AI Enemy 캐릭터의 이동 로직을 구현한 어빌리티 
 */

using Character;
using Controller.AI;
using CustomEvents;
using UnityEngine;

namespace AbilitySystem.Ability
{
    public class Ability_EnemyMove : AbilityBase
    {
        private AIController _controller;
        private float _moveDirection = 0;
        [field: SerializeField] public AudioClip PlayClip { get; set; }

        public override void Init(AbilitySystemComponent ownerASC, AbilitySpec spec)
        {
            base.Init(ownerASC, spec);
            InstancingPolicy = EAbilityInstancingPolicy.InstancePerCharacter;
        }

        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
            
            _controller = OwnerCharacter.GetController<AIController>();
            Managers.SoundManager.PlaySound(PlayClip, ESoundType.SFX, $"Move_{_controller.GetHashCode()}", true);

            if (_controller == null)
            {
                EndAbility();
            }
        }

        protected override void OnEndAbility()
        {
            base.OnEndAbility();
            _controller.CharacterState = ECharacterState.Idle;
            _moveDirection = 0;
            Managers.SoundManager.StopLoopSFX($"Move_{_controller.GetHashCode()}");
            OwnerCharacter.UpdateMove(_moveDirection);
        }
        protected override void UpdateAbility()
        {
            base.UpdateAbility();
            Move();
        }

        private void Move()
        {
            float destRange = _controller.DestX - OwnerCharacter.CharacterRigidbody.position.x;
            
            if (destRange > 0) // 타겟이 오른쪽에 있을 경우
            {
                _moveDirection = 1f;
            }
            else // 타겟이 왼쪽에 있을 경우
            {
                _moveDirection = -1f;
            }
            
            // 이동 방향을 바라보도록 방향 조정
            if (_moveDirection * OwnerCharacter.ForwardDirection < 0 && OwnerCharacter.IsGrounded)
            {
                OwnerCharacter.ForwardDirection = _moveDirection;
            }
            
            // 플레이어가 공격 범위 안에 있을 경우 공격 수행
            if (_controller.IsCloseToAttack())
            {
                _controller.CharacterState = ECharacterState.Attack;
                EndAbility();
                return;
            }
            
            // 캐릭터 이동을 업데이트
            OwnerCharacter.UpdateMove(_moveDirection);
            
            if (Mathf.Abs(_controller.DestX - OwnerCharacter.CharacterRigidbody.position.x) < 0.05)
            {
                _controller.CharacterState = ECharacterState.Idle;
                EndAbility();
            }
            else
            {
                OwnerCharacter.PlayAnimation("Walk");
            }
            
        }
    }
}