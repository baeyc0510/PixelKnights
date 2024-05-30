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

    [SerializeField] private string _clipName;

    public void Play()
    {

        Managers.SoundManager.PlaySound(_clipName, ESoundType.SFX);

    }

}