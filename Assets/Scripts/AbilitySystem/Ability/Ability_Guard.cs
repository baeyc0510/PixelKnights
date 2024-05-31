/*
 * Class: Ability_Guard
 * Author: Yuchan Bae
 * Created: 2024년 5월 11일 토요일
 * Description: 가드 및 패링 어빌리티
 */

using AbilitySystem.Effect;
using Character.Enemy;
using CustomEvents;
using UnityEngine;
using UnityEngine.InputSystem;
using Utils;
using VFX;

namespace AbilitySystem.Ability
{
    public class Ability_Guard : AbilityBase, ISoundPlayable
    {
        public float ParryingDuration = 0.1f;
        public float ParryingDamage = 10.0f;
        public EffectData GuardEffect;
        public EffectData ParryEffect;
        public GameObject ParryVFX;
        public CameraShakeEvent CameraShake;
        [field:SerializeField] public AudioClip PlayClip { get; set; }
        
        private float _guradStartTime;
        private EffectHandle _guardEffectHandle;
        private EffectHandle _parryEffectHandle;


        public override void OnGrantedAbility(AbilitySystemComponent ownerASC, AbilitySpec spec, AbilityActivationInfo activationInfo)
        {
            base.OnGrantedAbility(ownerASC, spec, activationInfo);
            
            // 가드키를 떼면 어빌리티 종료
            OnAbilityInputCanceled += GuardCanceled;
        }

        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
            Guard();
            
            WaitEvent(EEventNames.Hit, (evt) =>
            {
                if (evt.OptionalObject is not EnemyBase enemy)
                {
                    EndAbility();
                    return;
                }

                float enemyDirection = enemy.transform.position.x - OwnerCharacter.transform.position.x;

                Managers.SoundManager.PlaySound(PlayClip, ESoundType.SFX, "", false);

                // 피격 발생시 내가 적을 바라보고 있지 않으면 가드 종료
                if (enemyDirection * OwnerCharacter.ForwardDirection < 0.0f)
                {
                    EndAbility();
                }
                else
                {
                    // 가드 중 피격시 Guard_hit 애니메이션 재생
                    OwnerCharacter.PlayAnimation("Guard_Hit");
                    EndAbilityOnAnimationEnded("Guard_Hit");
            
                    // 가드 시작 후 ParryingDuration 안에 피격시 패링 발동
                    if (Time.time <= _guradStartTime + ParryingDuration)
                    {
                        Parry();
                        HitResult hitResult = new HitResult();
                        enemy.TakeDamage(hitResult, OwnerCharacter,ParryingDamage);
                        if (hitResult.HitCount > 0 && CameraShake != null)
                        {
                            CameraShake.TriggerEvent();
                        }
                    }
                }
            });
        }

        private void Guard()
        {
            Debug.Log("Guard Start");
            
            _guradStartTime = Time.time;
            
            // Guard Damage
            if (GuardEffect != null)
            {
                _guardEffectHandle = OwnerASC.ApplyEffect(GuardEffect);
            }
            
            // Guard 애니메이션 재생
            OwnerCharacter.PlayAnimation("Guard");
        }

        private void EndGuard()
        {
            OwnerCharacter.PlayAnimation("Idle");
            
            if (_guardEffectHandle.IsValid())
            {
                OwnerASC.RemoveEffect(_guardEffectHandle);
            }
        }
        
        private void Parry()
        {
            Debug.Log("Parrying");
            
            if (ParryEffect != null)
            {
               _parryEffectHandle = OwnerASC.ApplyEffect(ParryEffect);
            }

            if (ParryVFX != null)
            {
                VFXComponent vfx = GameplayLibrary.SpawnVFX(ParryVFX, OwnerCharacter.transform);
                bool flip = vfx.VFXRenderer.flipX;
                vfx.VFXRenderer.flipX = OwnerCharacter.ForwardDirection > 0.0f ? flip : !flip;
                
                vfx.Activate(true);
            }
        }

        private void EndParry()
        {
            if (_parryEffectHandle.IsValid())
            {
                OwnerASC.RemoveEffect(_parryEffectHandle);    
            }
        }

        private void GuardCanceled(InputAction.CallbackContext context)
        {
            EndAbility();
        }
        
        protected override void OnEndAbility()
        {
            base.OnEndAbility();
            EndGuard();
            EndParry();
        }
    }
}