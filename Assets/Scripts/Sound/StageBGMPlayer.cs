using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageBGMPlayer : MonoBehaviour
{

    [System.Serializable]
    public class StageBGM
    {

        public int StageId;
        public AudioClip BGM;

    }

    [SerializeField] private List<StageBGM> _stageBGMContainer;

    private string _currentKey = "";

    private void Awake()
    {

        Managers.Gameplay.OnStageChange += HandleStageChanged;

    }

    private void Start()
    {

        HandleStageChanged(0);

    }

    private void HandleStageChanged(int obj)
    {

        Managers.SoundManager.StopBGM(_currentKey);
        var clip = _stageBGMContainer.Find(x => x.StageId == obj).BGM;
        Managers.SoundManager.PlaySound(clip, ESoundType.BGM, $"Stage_{obj}");
        _currentKey = $"Stage_{obj}";

    }

    private void OnDestroy()
    {

        Managers.Gameplay.OnStageChange -= HandleStageChanged;

    }

}
