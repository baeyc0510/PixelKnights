using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BGMPlayer : MonoBehaviour
{

    [SerializeField] private AudioClip _bgmClip;
    [SerializeField] private bool _stopOnDestroy = true;

    private void Start()
    {

        Managers.SoundManager.PlaySound(_bgmClip, ESoundType.BGM, _bgmClip.name);

    }

    public void StopBGM()
    {

        Managers.SoundManager.StopBGM(_bgmClip.name);

    }

    private void OnDestroy()
    {

        if (_stopOnDestroy)
        {

            StopBGM();

        }


    }

}
