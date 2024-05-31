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
using System.Collections.Generic;
using UnityEngine;
using Utils;

namespace AbilitySystem.Ability
{
    public class Ability_Hurt : AbilityBase, ISoundPlayable
    {
        public bool BlinkOnHit = false;
        private Coroutine _waitTask;
        private ControllerBase _controller;
        
        private SpriteRenderer _spriteRenderer;
        public float BlinkBrightness = 1.8f;
        public float BlinkAlpha = 0.7f;
        private float _blinkDuration;
        public List<CustomEvent> HitEvents;

        private float _originalBrightness = 1.0f;
        private float _elapsedTime = 0.0f;
        private bool _blinking = true;
        private static readonly int Brightness = Shader.PropertyToID("_Brightness");

         [field:SerializeField] public AudioClip PlayClip { get; set; }

        public override void Init(AbilitySystemComponent ownerASC, AbilitySpec spec)
        {
            base.Init(ownerASC, spec);
            
            InstancingPolicy = EAbilityInstancingPolicy.InstancePerCharacter;
            _controller = OwnerCharacter.GetController<ControllerBase>();
            _spriteRenderer = OwnerCharacter.CharacterSpriteRenderer;
            _blinkDuration = OwnerCharacter.GetAnimationLength("Hurt");
        }
        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
            if (OwnerCharacter != null)
            {
                OwnerCharacter.PlayAnimation("Hurt");

                foreach(var item in HitEvents)
                {

                    item.TriggerEvent();

                }

                Managers.SoundManager.PlaySound(PlayClip, ESoundType.SFX, PlayClip.name, false);

                _waitTask = this.WaitSeconds(OwnerCharacter.GetAnimationLength("Hurt"), () =>
                {
                    EndAbility();
                });

                if (_controller is AIController aiController)
                {
                    aiController.CharacterState = ECharacterState.Idle;
                }

                _blinking = true;
            }
        }

       

        protected override void UpdateAbility()
        {
            base.UpdateAbility();

            if (BlinkOnHit)
            {
                if (_spriteRenderer != null && _elapsedTime <= _blinkDuration)
                {
                    _elapsedTime += Time.deltaTime;

                    float halfDuration = _blinkDuration / 2;
                    float t = Mathf.Clamp01(_elapsedTime / halfDuration);

                    float brightness;
                    float alpha;
                    
                    if (_blinking)
                    {
                        brightness = Mathf.SmoothStep(_originalBrightness, BlinkBrightness, t);
                        alpha = Mathf.SmoothStep(1.0f, BlinkAlpha, t);
                        
                        if (t >= 1.0)
                        {
                            _blinking = false;
                            _elapsedTime = 0.0f;
                        }
                    }
                    else
                    {
                        brightness = Mathf.SmoothStep(BlinkBrightness, _originalBrightness, t);
                        alpha = Mathf.SmoothStep(BlinkAlpha, 1.0f, t);
                    }
                    
                    var color = _spriteRenderer.color;
                    color = new Color(color.r, color.g, color.b, alpha);
                    
                    _spriteRenderer.color = color;
                    _spriteRenderer.material.SetFloat(Brightness, brightness);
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

            if (_spriteRenderer != null)
            {
                var color = _spriteRenderer.color;
                color = new Color(color.r, color.g, color.b, 1.0f);
                _spriteRenderer.color = color;
                _spriteRenderer.material.SetFloat(Brightness, 1.0f);
            }
        }
    }
}