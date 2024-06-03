using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Sound
{
    public enum ESoundType
    {
        SFX,
        BGM
    }

    public enum ESoundPlayType
    {
        Once,
        Loop
    }
    
    [System.Serializable]
    public class SFXInfo
    {
        public ESoundType SoundType = ESoundType.SFX;
        public ESoundPlayType PlayType = ESoundPlayType.Once;
        public List<AudioClip> Clips;
        public bool SelectRandom = false;

        public AudioClip GetClip()
        {
            if (Clips.Count == 0)
            {
                return null;
            }
            
            if (SelectRandom)
            {
                int randomIndex = Random.Range(0, Clips.Count);
                return Clips[randomIndex];
            }
            else
            {
                return Clips[0];
            }
        }
        public string GetSoundKey(AudioClip audioClip, Guid instigatorGuid)
        {
            return $"{audioClip.name}{instigatorGuid.ToString()}";
        }
    }
    
    [System.Serializable]
    public class AbilitySFXInfo : SFXInfo
    {
        public EGameplayTag AbilityTag = EGameplayTag.None;
        public bool PlayOnActivation = true;
        public bool PlayOnEnd = false;
        public bool PlayOnCancel = false;
    }
}