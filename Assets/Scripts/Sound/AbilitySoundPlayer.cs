/*
* Class: AbilitySoundPlayer
* Author: 배유찬
* Created: 2024년 6월 2일 월요일
* Description: 어빌리티의 SFX 재생 컴포넌트
*/

using AbilitySystem;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Sound
{
    public class AbilitySoundPlayer : InitBase
    {
        [SerializeField] private List<AbilitySFXInfo> _abilitySounds = new List<AbilitySFXInfo>();

        private SFXPlayerComponent _sfxPlayer;
        private AbilitySystemComponent _asc;

        protected override void Awake()
        {
            base.Awake();
        }

        protected override bool Initialize()
        {
            base.Initialize();

            _sfxPlayer = gameObject.GetOrAddComponent<SFXPlayerComponent>();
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
        public void RegisterPlaySoundEvent(AbilitySFXInfo sfxInfo)
        {
            if (_asc != null)
            {
                if (sfxInfo.PlayOnActivation)
                {
                    _asc.WaitOnActivateAbility(sfxInfo.AbilityTag,(() => PlaySound(sfxInfo)));
                    if (sfxInfo.PlayType == ESoundPlayType.Loop)
                    {
                        _asc.WaitOnEndAbility(sfxInfo.AbilityTag,(() => EndLoopSound(sfxInfo)));    
                    }
                }

                if (sfxInfo.PlayOnEnd)
                {
                    _asc.WaitOnEndAbility(sfxInfo.AbilityTag,(() => PlaySound(sfxInfo)));
                }
                
                if (sfxInfo.PlayOnCancel)
                {
                    _asc.WaitOnCancelAbility(sfxInfo.AbilityTag,(() => PlaySound(sfxInfo)));
                }
                
            }
        }

        private void PlaySound(AbilitySFXInfo sfxInfo)
        {
            if (sfxInfo.PlayType == ESoundPlayType.Loop)
            {
                _sfxPlayer.PlayLoopSFX(sfxInfo.GetClip());
            }
            else
            {
                if (sfxInfo.Clips.Count > 1 && !sfxInfo.SelectRandom)
                {
                    foreach (var clip in sfxInfo.Clips)
                    {
                        _sfxPlayer.PlayAudioClip(clip); 
                    }
                }
                else
                {
                    _sfxPlayer.PlayAudioClip(sfxInfo.GetClip());    
                }
                
            }
        }

        private void EndLoopSound(AbilitySFXInfo sfxInfo)
        {
            if (sfxInfo.PlayType == ESoundPlayType.Loop)
            {
                foreach (var clip in sfxInfo.Clips)
                {
                    _sfxPlayer.StopLoopSFX(clip);    
                }
            }
        }
    }
}