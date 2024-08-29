/*
 * Class: Ability_MushroomAttack
 * Author: Yuchan Bae
 * Created: 2024년 5월 11일 토요일
 * Description: 버섯 몬스터 기본 어택 어빌리티 (독 장판 소환)
 */

using Character;
using Controller.AI;
using CustomEvents;
using UnityEngine;
using Utils;
using VFX;

namespace AbilitySystem.Ability
{
    public class Ability_MushroomAttack :AbilityBase
    {
        public string AttackAnimName = "Attack1";
        public GameObject PoisonBreathPrefab;
        public GameObject PoisonPrefab;
        public float PoisonDuration;
        public Vector2 PoisonSpawnOffset = new Vector2(0.5f, 0.0f);
        
        private AIController _controller;

        private Coroutine _waitTask;
        
        public override void Init(AbilityActivationInfo activationInfo)
        {
            base.Init(activationInfo);
            _controller = OwnerCharacter.GetController<AIController>();
        }

        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
            
            _controller.FacingToTarget();
            OwnerCharacter.PlayAnimation(AttackAnimName);
            
            _waitTask = ReserveEndWithAnimation(AttackAnimName);
            
            WaitEvent(EAnimationEvent.Breath, (evt) =>
            {
                VFXComponent breathVfx = GameplayLibrary.SpawnVFX(PoisonBreathPrefab, OwnerCharacter.transform, new Vector3(0.2f,-0.15f,0.0f) * OwnerCharacter.ForwardDirection);
                breathVfx.VFXRenderer.flipX = !(OwnerCharacter.ForwardDirection > 0.0f);
                breathVfx.Activate(true);
            });
            
            WaitEvent(EAnimationEvent.Poison, (evt) =>
            {
                var pos = new Vector3(PoisonSpawnOffset.x * OwnerCharacter.ForwardDirection, PoisonSpawnOffset.y, 0);
                VFXComponent poisonVfx = GameplayLibrary.SpawnVFX(PoisonPrefab,
                    OwnerCharacter.transform.position + pos);
                
                
                poisonVfx.VFXRenderer.flipX = !(OwnerCharacter.ForwardDirection > 0.0f);
                poisonVfx.Activate(false,true,PoisonDuration);
            });
        }

        protected override void OnEndAbility()
        {
            base.OnEndAbility();
            _controller.CharacterState = ECharacterState.Idle;

            if (_waitTask != null)
            {
                StopCoroutine(_waitTask);
                _waitTask = null;
            }
        }
    }
}