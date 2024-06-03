/*
* Class: SFXPlayer
* Author: 최대원
* Created: 2024년 5월 30일 목요일
* Description: SFX재생기
*/

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SFXPlayer : MonoBehaviour
{

    protected Guid _guid;

    private void Awake()
    {
        
        _guid = Guid.NewGuid();

    }

    public virtual void Play(string clipName)
    {

        Managers.SoundManager.PlaySound(AddressTable.SoundAddress(clipName), ESoundType.SFX);

    }

    public virtual void Play(AudioClip clip)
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