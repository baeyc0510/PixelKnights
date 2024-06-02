/*
* Class: SFXPlayer
* Author: 최대원
* Created: 2024년 5월 30일 목요일
* Description: SFX재생기
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SFXPlayer : MonoBehaviour
{

    public virtual void Play(string clipName)
    {

        Managers.SoundManager.PlaySound(AddressTable.SoundAddress(clipName), ESoundType.SFX);

    }

    public virtual void Plat(AudioClip clip)
    {

        Managers.SoundManager.PlaySound(clip, ESoundType.SFX, "", false);

    }

}