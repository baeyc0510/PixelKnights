using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BGMPlayer : MonoBehaviour
{

    [SerializeField] private AudioClip _bgmClip;

    private void Start()
    {

        Managers.SoundManager.PlaySound(_bgmClip, ESoundType.BGM, _bgmClip.name);

    }

    private void OnDestroy()
    {

        Managers.SoundManager.StopBGM(_bgmClip.name);

    }

}
