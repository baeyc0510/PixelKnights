/*
 * Class: Ability_TlantHurt
 * Author: Yuchan Bae
 * Created: 2024년 8월 19일 월요일
 * Description: (Write DESCRIPTION)
 */

using Controller;
using UnityEngine;
using Utils;

namespace AbilitySystem.Ability
{
    public class Ability_TlantHurt : AbilityBase
    {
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
            _waitTask = this.WaitSeconds(BlinkDuration, () =>
            {
                EndAbility();
            });
            if (OwnerCharacter != null)
            {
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