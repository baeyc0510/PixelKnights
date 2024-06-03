/*
* Class: StageSFXPlayer
* Author: 최대원
* Created: 2024년 5월 30일 목요일
* Description: 스테이지 SFX 사운드
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageSFXPlayer : SFXPlayer
{

    [SerializeField] private int _targetStage;

    public override void Play(string clipName)
    {

        if (Managers.Gameplay.GetCurrentStage().StageId != _targetStage) return;

        base.Play(clipName);

    }

}
