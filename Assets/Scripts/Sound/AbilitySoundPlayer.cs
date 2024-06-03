using AbilitySystem;
using CustomEvents;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Utils;
using CustomEvent = CustomEvents.CustomEvent;

namespace Sound
{
    public class AbilitySoundPlayer : InitBase
    {
        [SerializeField] private List<AbilitySoundInfo> _abilitySounds = new List<AbilitySoundInfo>();
        
        private AbilitySystemComponent _asc;
        
        protected override bool Initialize()
        {
            base.Initialize();

            _asc = gameObject.GetOrAddComponent<AbilitySystemComponent>();
            
            RegisterSoundEvents();
            
            return true;
        }

        private void RegisterSoundEvents()
        {
            foreach (var soundInfo in _abilitySounds)
            {
                RegisterPlaySoundEvent(soundInfo);
            }
        }
        
        /// <summary>
        /// SoundInfo를 읽어 어빌리티 활성/종료/취소 이벤트 발생시 사운드 재생 
        /// </summary>
        /// <param name="soundInfo">AbilitySoundInfo</param>
        public void RegisterPlaySoundEvent(AbilitySoundInfo soundInfo)
        {
            if (_asc != null)
            {
                if (soundInfo.PlayOnActivation)
                {
                    _asc.WaitOnActivateAbility(soundInfo.AbilityTag,(() => PlaySound(soundInfo)));
                }

                if (soundInfo.PlayOnEnd)
                {
                    _asc.WaitOnEndAbility(soundInfo.AbilityTag,(() => PlaySound(soundInfo)));
                }
                
                if (soundInfo.PlayOnCancel)
                {
                    _asc.WaitOnCancelAbility(soundInfo.AbilityTag,(() => PlaySound(soundInfo)));
                }
            }
        }

        private void PlaySound(AbilitySoundInfo soundInfo)
        {
            Managers.SoundManager?.PlaySound(soundInfo.SoundClip,ESoundType.SFX,$"SFX_{gameObject.name}{gameObject.GetInstanceID()}_{soundInfo.AbilityTag}");
        }
    }
}