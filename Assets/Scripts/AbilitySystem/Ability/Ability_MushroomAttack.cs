/*
 * Class: Ability_MushroomAttack
 * Author: Yuchan Bae
 * Created: 2024년 5월 11일 토요일
 * Description: (Write DESCRIPTION)
 */

using Character;
using Controller.AI;
using UnityEngine;
using Utils;
using VFX;

namespace AbilitySystem.Ability
{
    public class Ability_MushroomAttack :AbilityBase
    {
        public string AttackAnimName = "Attack1";
        public GameObject PoisonPrefab;
        public float PoisonDuration;
        public Vector2 PoisonSpawnOffset = new Vector2(0.5f, 0.0f);
        
        private AIController _controller;
        public override void Init(AbilitySystemComponent ownerASC, AbilitySpec spec)
        {
            base.Init(ownerASC, spec);
            _controller = OwnerCharacter.GetController<AIController>();
        }

        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
            
            _controller.FacingToTarget();
            OwnerCharacter.PlayAnimation(AttackAnimName);
            EndAbilityOnAnimationEnded(AttackAnimName);
            
            WaitEvent("Attack", (evt) =>
            {
                VFXComponent vfx = GameplayLibrary.SpawnVFX(PoisonPrefab,
                    OwnerCharacter.transform.position + (Vector3)PoisonSpawnOffset * OwnerCharacter.ForwardDirection);
                
                vfx.VFXRenderer.flipX = !(OwnerCharacter.ForwardDirection > 0.0f);
                vfx.Activate(false,true,PoisonDuration);
            });
        }

        protected override void OnEndAbility()
        {
            base.OnEndAbility();
            _controller.CharacterState = ECharacterState.Idle;
        }
    }
}