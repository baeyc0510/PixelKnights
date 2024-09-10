/*
 * Class: Manager_Sound
 * Author: 최대원
 * Created: 2024년 4월 24일 수요일
 * Description: 음향 관리 매니저
 */

using Sound;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class Manager_Sound : MonoBehaviour
{
    public const float MAX_VOLUME = 0;
    public const float MIN_VOLUME = -80;

    private AudioSource _currentBGM;
    private Dictionary<string, GameObject> _loopSoundContainer = new Dictionary<string, GameObject>();
    private AudioMixerGroup _sfxMixer;
    private AudioMixerGroup _bgmMixer;
    [SerializeField] private AudioMixer _mainMixer;

    /// <summary>
    /// 실재로 사운드를 플래이하는 함수
    /// </summary>
    /// <param name="clip"></param>
    /// <param name="type"></param>
    /// <param name="isLoop"></param>
    private void Play(AudioClip clip, ESoundType type, string address, bool isLoop, bool isAsync)
    {

        if (clip == null) return;

        var obj = new GameObject(address).AddComponent<AudioSource>();

        obj.clip = clip;
        obj.loop = (type == ESoundType.BGM);
        obj.outputAudioMixerGroup = type == ESoundType.BGM ? _bgmMixer : _sfxMixer;

        if (type == ESoundType.BGM)
        {
            if (_currentBGM != null && _currentBGM.clip == obj.clip)
            {
                Destroy(obj);
                return;
            }
            StopBGM();
            obj.loop = true;
            _currentBGM = obj;
            DontDestroyOnLoad(_currentBGM);
        }
        else
        {

            if (isLoop)
            {

                obj.loop = true;

                if (!_loopSoundContainer.ContainsKey(address))
                {


                    _loopSoundContainer.Add(address, obj.gameObject);

                }
                else
                {

                    Destroy(obj.gameObject);

                }


            }
            else
            {
                Destroy(obj.gameObject,clip.length);
            }

            if (isAsync)
            {

                DontDestroyOnLoad(obj.gameObject);

            }


        }

        obj.Play();

    }

    /// <summary>
    /// 초기화
    /// </summary>
    public void Init()
    {
        //_mainMixer = Managers.AssetManager.GetLoadedAsset<AudioMixer>("MainMixer");
        _sfxMixer = _mainMixer.FindMatchingGroups("SFX")[0];
        _bgmMixer = _mainMixer.FindMatchingGroups("BGM")[0];

        var config = Managers.SaveManager.Config;

        // SetMainVolume(config.MainVolume);
        // SetBGMVolume(config.BGMVolume);
        // SetSFXVolume(config.SFXVolume);
        
        SetMainVolume(50.0f);
        SetBGMVolume(50.0f);
        SetSFXVolume(50.0f);

    }

    public void PlaySound(ESoundName soundName, GameObject instigator=null)
    {
        if (soundName == ESoundName.None)
        {
            return;
        }
        
        
        SFXInfo sfxInfo = Managers.DataManager.GetSoundData(soundName);
        if (sfxInfo == null||sfxInfo.Clips.Count == 0)
        {
            return;
        }

        var clip = sfxInfo.GetClip();
        if (clip == null)
        {
            return;
        }
        
        string instigatorName = instigator != null ? $"_{instigator.name}({instigator.GetInstanceID()})" : "";
        
        if (sfxInfo.PlayType == ESoundPlayType.Loop)
        {
            Managers.SoundManager.PlaySound(clip, ESoundType.SFX, $"{clip.name}{instigatorName}", true);
        }
        else
        {
            if (sfxInfo.Clips.Count > 1 && !sfxInfo.SelectRandom)
            {
                foreach (var selectedClip in sfxInfo.Clips)
                {
                    Managers.SoundManager.PlaySound(selectedClip, ESoundType.SFX, $"{selectedClip.name}{instigatorName}", false);
                }
            }
            else
            {
                
                Managers.SoundManager.PlaySound(clip, ESoundType.SFX, $"{clip.name}{instigatorName}", false);
            }
        }
    }
    
    public void StopLoopSFX(ESoundName soundName, GameObject instigator=null)
    {
        if (soundName == ESoundName.None)
        {
            return;
        }
        SFXInfo sfxInfo = Managers.DataManager.GetSoundData(soundName);
        if (sfxInfo == null || sfxInfo.Clips.Count == 0)
        {
            return;
        }

        string instigatorName = instigator != null ? $"_{instigator.name}({instigator.GetInstanceID()})" : "";
        
        if (sfxInfo.PlayType == ESoundPlayType.Loop)
        {
            foreach (var clip in sfxInfo.Clips)
            {
                StopLoopSFX($"{clip.name}{instigatorName}");
            }
        }
    }
    
    public void MuteSound(ESoundName soundName, UnityEngine.Object instigator = null)
    {
        if (soundName == ESoundName.None)
        {
            return;
        }

        // 사운드 정보 가져오기
        SFXInfo sfxInfo = Managers.DataManager.GetSoundData(soundName);
        if (sfxInfo == null)
        {
            return;
        }

        // 인스티게이터 이름 구성
        string instigatorName = instigator != null ? $"_{instigator.name}({instigator.GetInstanceID()})" : "";

        // 루프 사운드 또는 일반 사운드 처리
        if (sfxInfo.PlayType == ESoundPlayType.Loop)
        {
            foreach (var clip in sfxInfo.Clips)
            {
                MuteLoopSFX($"{clip.name}{instigatorName}", true);
            }
        }
        else
        {
            foreach (var clip in sfxInfo.Clips)
            {
                MuteNonLoopSFX($"{clip.name}{instigatorName}", true);
            }
        }
    }

    /// <summary>
    /// 루프 SFX를 음소거 또는 음소거 해제
    /// </summary>
    private void MuteLoopSFX(string sfxName, bool mute)
    {
        if (_loopSoundContainer.TryGetValue(sfxName, out var obj))
        {
            var audioSource = obj.GetComponent<AudioSource>();
            if (audioSource != null)
            {
                audioSource.mute = mute;
            }
        }
    }

    /// <summary>
    /// 비루프 SFX를 음소거 또는 음소거 해제
    /// </summary>
    private void MuteNonLoopSFX(string sfxObjName, bool mute)
    {
        // 현재 씬의 모든 AudioSource를 순회하며 GameObject의 이름과 비교
        var audioSources = FindObjectsOfType<AudioSource>();
        foreach (var audioSource in audioSources)
        {
            if (audioSource.gameObject.name == sfxObjName)
            {
                audioSource.mute = mute;
            }
        }
    }
    
    public void UnmuteSound(ESoundName soundName, UnityEngine.Object instigator = null)
    {
        if (soundName == ESoundName.None)
        {
            return;
        }

        // 사운드 정보 가져오기
        SFXInfo sfxInfo = Managers.DataManager.GetSoundData(soundName);
        if (sfxInfo == null)
        {
            return;
        }

        // 인스티게이터 이름 구성
        string instigatorName = instigator != null ? $"_{instigator.name}({instigator.GetInstanceID()})" : "";

        // 루프 사운드 또는 일반 사운드 처리
        if (sfxInfo.PlayType == ESoundPlayType.Loop)
        {
            foreach (var clip in sfxInfo.Clips)
            {
                MuteLoopSFX($"{clip.name}{instigatorName}",false);
            }
        }
        else
        {
            foreach (var clip in sfxInfo.Clips)
            {
                MuteNonLoopSFX($"{clip.name}{instigatorName}",false);
            }
        }
    }

    

    /// <summary>
    /// Clip이름과 같은 Clip을 찾아 재생시킨다
    /// </summary>
    /// <param name="clipName">클립 이름</param>
    /// <param name="type">클립 타입</param>
    public void PlaySound(string clipName, ESoundType type, bool isLoop = false, bool isAsync = false)
    {

        var clip = Managers.AssetManager.GetLoadedAsset<AudioClip>(clipName);
        
        if(clip != null)
        {

            PlaySound(clip, type, clipName, isLoop, isAsync);

        }

    }

    /// <summary>
    /// Clip을 재생시킨다
    /// </summary>
    /// <param name="clip">클립</param>
    /// <param name="type">클립 타입</param>
    public void PlaySound(AudioClip clip, ESoundType type, string address  = "", bool isLoop = false, bool isAsync = false)
    {

        Play(clip, type, address, isLoop, isAsync);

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

    /// <summary>
    /// BGM을 멈춘다
    /// </summary>
    /// <param name="bgmName"></param>
    public void StopBGM()
    {
        if (_currentBGM != null)
        {
            Destroy(_currentBGM.gameObject);    
        }
    }

    /// <summary>
    /// 루프하는 SFX를 멈춘다
    /// </summary>
    /// <param name="sfxName"></param>
    public void StopLoopSFX(string sfxName)
    {

        if(_loopSoundContainer.TryGetValue(sfxName, out var obj))
        {

            _loopSoundContainer.Remove(sfxName);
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

    public AudioSource GetCurrentBgm()
    {
        return _currentBGM;
    }

}