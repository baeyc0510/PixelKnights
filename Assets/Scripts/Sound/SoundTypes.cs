/*
 * Class: SoundTypes
 * Author: Yuchan Bae
 * Created: 2024년 6월 2일 일요일
 * Description: Sound 관련 Types
 */

using GameplayTagSystem;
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
        [SerializeField] private ESoundName _soundName = ESoundName.None;
        public ESoundName SoundName => _soundName;
        public ESoundType SoundType = ESoundType.SFX;
        public ESoundPlayType PlayType = ESoundPlayType.Once;
        public List<AudioClip> Clips = new List<AudioClip>();
        public bool SelectRandom = false;

        public SFXInfo() { }
        public SFXInfo(ESoundName soundName)
        {
            _soundName = soundName;
        }
        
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

        public void Reset()
        {
            SoundType = ESoundType.SFX;
            PlayType = ESoundPlayType.Once;
            SelectRandom = false;
            Clips = new List<AudioClip>();
        }
    }
    
    [System.Serializable]
    public class AbilitySFXInfo
    {
        public GameplayTag AbilityTag = new GameplayTag();
        public ESoundName SoundNameToPlay = ESoundName.None;
        public bool PlayOnActivation = true;
        public bool PlayOnEnd = false;
        public bool PlayOnCancel = false;
    }

    public enum ESoundName
    {
        None = 0,

        UI_DefaultClick = 1,
        UI_Open = 2,
        UI_Close = 3,
        UI_MoveItem = 4,
        UI_Hover = 5,
        UI_EquipItem = 6,

        EVT_GameOver = 101,
        EVT_QuestAccept = 111,
        EVT_QuestComplete = 112,
        EVT_Teleport = 121,

        BGM_Stage0 = 201,
        BGM_Stage1 = 202,
        BGM_Stage2 = 203,
        BGM_Stage3 = 204,
        BGM_Stage4 = 205,
        BGM_Stage5 = 206,

        KnightWalk = 301,
        KnightAttackWeak = 302,
        KnightAttackStrong = 303,
        KnightHit = 304,
        KnightDash = 305,
        KnightRelayAttack = 306,
        KnightJump = 307,
        KnightGuard = 308,
        KnightSwordWoosh = 309,


        GoblinHit = 401,
        GoblinAttack = 402,
        GoblinDie = 403,

        MushroomHit = 411,
        MushroomAttack = 412,
        MushroomDie = 413,

        SlimeHit = 421,
        SlimeAttack = 422,
        SlimeJump = 423,
        SlimeDie = 424,

        TlantHit = 431,
        TlantAttack = 432,
        TlantDie = 433,
        
        SkeletonHit = 441,
        SkeletonAttack = 442,
        SkeletonDie = 443,
        
        OgreHit = 451,
        OgreAttack = 452,
        OgreDie = 453,
        
        WerewolfHit = 461,
        WerewolfAttack = 462,
        WerewolfDie = 463,
    }
}