using UnityEngine;

namespace Sound
{
    public enum ESoundType
    {
        SFX,
        BGM
    }
    [System.Serializable]
    public class AbilitySoundInfo
    {
        public EGameplayTag AbilityTag = EGameplayTag.None;
        public bool PlayOnActivation = true;
        public bool PlayOnEnd = false;
        public bool PlayOnCancel = false;
        public AudioClip SoundClip;
    }
}