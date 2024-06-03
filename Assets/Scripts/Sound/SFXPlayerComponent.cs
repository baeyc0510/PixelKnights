/*
 * Class: SFXPlayer
 * Author: 최대원
 * Created: 2024년 5월 30일 목요일
 * Description: SFX재생기
 */

using Sound;
using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class SFXPlayerComponent : InitBase
{

    protected Guid _guid;

    protected override bool Initialize()
    {
        base.Initialize();
        _guid = Guid.NewGuid();
        return true;
    }

    public virtual void PlayByName(string clipName)
    {

        Managers.SoundManager.PlaySound(AddressTable.SoundAddress(clipName), ESoundType.SFX);

    }

    public virtual void PlayAudioClip(AudioClip clip)
    {
        Managers.SoundManager.PlaySound(clip, ESoundType.SFX, "", false);
    }

    public virtual void PlayLoopSFX(AudioClip clip)
    {

        Managers.SoundManager.PlaySound(clip, ESoundType.SFX, $"{clip.name}{_guid.ToString()}", true);

    }

    public virtual void StopLoopSFX(AudioClip clip)
    {

        Managers.SoundManager.StopLoopSFX($"{clip.name}{_guid.ToString()}");

    }
    
    private void OnDestroy()
    {
        


    }

}