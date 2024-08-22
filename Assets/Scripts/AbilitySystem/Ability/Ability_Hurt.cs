/*
 * Class: Ability_Hurt
 * Author: Yuchan Bae
 * Created: 2024년 4월 6일 토요일
 * Description: 캐릭터 피격 이벤트를 처리하는 어빌리티
 */

using Character;
using Controller;
using Controller.AI;
using CustomEvents;
using Sound;
using System.Collections.Generic;
using UnityEngine;
using Utils;

namespace AbilitySystem.Ability
{
    public class Ability_Hurt : AbilityBase
    {
        public bool ShouldPlayHurt = true;
        public bool BlinkOnHit = false;
        private Coroutine _waitTask;
        private ControllerBase _controller;
        
        private SpriteRenderer _spriteRenderer;
        public Color BlinkColor = Color.white;
        public float BlinkDuration = 0.2f;
        
        private float _elapsedTime = 0.0f;

        private Color _originalTint;
        
        public override void Init(AbilitySystemComponent ownerASC, AbilitySpec spec)
        {
            base.Init(ownerASC, spec);
            InstancingPolicy = EAbilityInstancingPolicy.InstancePerCharacter;
            _controller = OwnerCharacter.GetController<ControllerBase>();
            _spriteRenderer = OwnerCharacter.CharacterSpriteRenderer;
        }
        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
            
            if (OwnerCharacter != null)
            {
                if (_controller is AIController aiController)
                {
                    aiController.CharacterState = ECharacterState.Idle;
                }
                
                if (ShouldPlayHurt)
                {
                    OwnerCharacter.PlayAnimation("Hurt");
                    _waitTask = this.WaitSeconds(OwnerCharacter.GetAnimationLength("Hurt"), () =>
                    {
                        EndAbility();
                    });    
                }
                else if (BlinkOnHit)
                {
                    _waitTask = this.WaitSeconds(BlinkDuration, () =>
                    {
                        EndAbility();
                    });
                }
                else
                {
                    EndAbility();
                }
                
                
                _spriteRenderer.SetTint(0.0f,BlinkColor);
            }
        }

       

        protected override void UpdateAbility()
        {
            base.UpdateAbility();

            if (BlinkOnHit)
            {
                if (_spriteRenderer != null)
                {
                    _elapsedTime += Time.deltaTime;

                    if (_elapsedTime <= BlinkDuration)
                    {
                        _spriteRenderer.SetTintFade(1.0f);
                    }
                    else
                    {
                        _spriteRenderer.SetTintFade(0.0f);
                    }
                }
            }
        }
        
        protected override void OnEndAbility()
        {
            base.OnEndAbility();
            if (_waitTask is not null)
            {
                StopCoroutine(_waitTask);
                _waitTask = null;
            }

            _elapsedTime = 0.0f;
            
            if (_spriteRenderer != null)
            {
                _spriteRenderer.SetTintFade(0.0f);
            }
        }
    }
}