/*
* Class: Manager_Sound
* Author: 최대원
* Created: 2024년 4월 24일 수요일
* Description: 음향 관리 매니저
*/
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public enum ESoundType
{

    SFX,
    BGM

}

public class Manager_Sound : MonoBehaviour
{

    public const float MAX_VOLUME = 0;
    public const float MIN_VOLUME = -80;

    private Dictionary<string, GameObject> _bgmContainer = new Dictionary<string, GameObject>();
    private AudioMixerGroup _sfxMixer;
    private AudioMixerGroup _bgmMixer;
    private AudioMixer _mainMixer;

    private void Play(AudioClip clip, ESoundType type)
    {

        var obj = new GameObject(clip.name).AddComponent<AudioSource>();

        obj.clip = clip;
        obj.loop = type == ESoundType.BGM;
        obj.outputAudioMixerGroup = type == ESoundType.BGM ? _bgmMixer : _sfxMixer;

        if (type == ESoundType.BGM)
        {

            if (!_bgmContainer.ContainsKey(clip.name))
            {

                _bgmContainer.Add(clip.name, obj.gameObject);

            }

        }
        else
        {

            StartCoroutine(SFXDestroyCo(obj.gameObject, clip.length));

        }

        obj.Play();

    }

    /// <summary>
    /// 초기화
    /// </summary>
    public void Init()
    {

        _mainMixer = Managers.AssetManager.GetLoadedAsset<AudioMixer>("MainMixer");
        _sfxMixer = _mainMixer.FindMatchingGroups("SFX")[0];
        _bgmMixer = _mainMixer.FindMatchingGroups("BGM")[0];

        var data = Managers.SaveManager.Data;

        SetMainVolume(data.MainVolume);
        SetBGMVolume(data.BGMVolume);
        SetSFXVolume(data.SFXVolume);

    }

    /// <summary>
    /// Clip이름과 같은 Clip을 찾아 재생시킨다
    /// </summary>
    /// <param name="clipName">클립 이름</param>
    /// <param name="type">클립 타입</param>
    public void PlaySound(string clipName, ESoundType type)
    {

        var clip = Managers.AssetManager.GetLoadedAsset<AudioClip>(clipName);
        
        if(clip != null)
        {

            PlaySound(clip, type);

        }

    }

    /// <summary>
    /// Clip을 재생시킨다
    /// </summary>
    /// <param name="clip">클립</param>
    /// <param name="type">클립 타입</param>
    public void PlaySound(AudioClip clip, ESoundType type)
    {

        Play(clip, type);

    }

    /// <summary>
    /// 효과음 볼륨을 설정
    /// </summary>
    /// <param name="value"></param>
    public void SetSFXVolume(float value)
    {

        _mainMixer.SetFloat("Volume_SFX", Mathf.Lerp(MIN_VOLUME, MAX_VOLUME, value));

    }

    /// <summary>
    /// 효과음 음량을 가져온다
    /// </summary>
    /// <returns></returns>
    public float GetSFXVolume()
    {

        if(_mainMixer.GetFloat("Volume_SFX", out var value))
        {

            return Mathf.InverseLerp(MIN_VOLUME, MAX_VOLUME, value);

        }

        return 0;

    }

    /// <summary>
    /// 배경음 볼륨을 설정
    /// </summary>
    /// <param name="value"></param>
    public void SetBGMVolume(float value)
    {

        _mainMixer.SetFloat("Volume_BGM", Mathf.Lerp(MIN_VOLUME, MAX_VOLUME, value));

    }

    /// <summary>
    /// 배경음 음량을 가져온다
    /// </summary>
    /// <returns></returns>
    public float GetBGMVolume()
    {

        if (_mainMixer.GetFloat("Volume_BGM", out var value))
        {

            return Mathf.InverseLerp(MIN_VOLUME, MAX_VOLUME, value);

        }

        return 0;

    }

    /// <summary>
    /// 메인 볼륨을 설정
    /// </summary>
    /// <param name="value"></param>
    public void SetMainVolume(float value)
    {

        _mainMixer.SetFloat("Volume_Main", Mathf.Lerp(MIN_VOLUME, MAX_VOLUME, value));

    }

    /// <summary>
    /// 메인 음량을 가져온다
    /// </summary>
    /// <returns></returns>
    public float GetMainVolume()
    {

        if (_mainMixer.GetFloat("Volume_Main", out var value))
        {

            return Mathf.InverseLerp(MIN_VOLUME, MAX_VOLUME, value);

        }

        return 0;

    }

    public void StopBGM(string bgmName)
    {

        if(_bgmContainer.TryGetValue(bgmName, out var obj))
        {

            Destroy(obj);

        }

    }

    /// <summary>
    /// 볼륨을 재설정
    /// </summary>
    public void ResetVolume()
    {

        SetBGMVolume(1);
        SetMainVolume(1);
        SetSFXVolume(1);

    }

    private IEnumerator SFXDestroyCo(GameObject obj, float time)
    {

        yield return new WaitForSeconds(time);

        Destroy(obj);

    }



}