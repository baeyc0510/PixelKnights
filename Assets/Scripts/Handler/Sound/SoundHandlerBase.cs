/*
* Class: SoundHandlerBase
* Author: 최대원
* Created: 2024년 05월 28일 화요일
* Description: 모든 SoundHander의 기본 클래스
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class SoundHandlerBase : MonoBehaviour
{

    [SerializeField] protected string soundName;
    [SerializeField] protected ESoundType soundType;

    /// <summary>
    /// 소리를 재생한다
    /// </summary>
    public virtual void PlaySound()
    {

        Managers.SoundManager.PlaySound(soundName, soundType);

    }

}
