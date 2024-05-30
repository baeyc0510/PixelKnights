/*
* Class: PlayerEventHandler
* Author: 최대원
* Created: 2024년 5월 29일 수요일
* Description: 플레이어 이벤트 관리 클래스
*/

using AbilitySystem;
using CustomEvents;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerEventHandler : MonoBehaviour
{

    private AbilitySystemComponent _playerASC;

    private void Start()
    {

        _playerASC = GetComponent<AbilitySystemComponent>();
        _playerASC.RegisterWaitEvent(EEventNames.Jump, JumpHandle);
        _playerASC.RegisterWaitEvent(EEventNames.Move, MoveHandle);
        _playerASC.RegisterWaitEvent(EEventNames.Attack, AttackHandle);
        _playerASC.RegisterWaitEvent(EEventNames.Hit, HitHandle);
        _playerASC.RegisterWaitEvent(EEventNames.Dash, DashHandle);

    }

    private void DashHandle(CustomEvent @event)
    {

        Managers.SoundManager.PlaySound(AddressTable.SoundAddress("Player_Dash"), ESoundType.SFX);

    }

    private void HitHandle(CustomEvent @event)
    {

        if (_playerASC.HasTag(EGameplayTag.Ability_Active_Guard))
        {

            Managers.SoundManager.PlaySound(AddressTable.SoundAddress("Player_Guard"), ESoundType.SFX);

        }
        else
        {

            Managers.SoundManager.PlaySound(AddressTable.SoundAddress("Player_Hit"), ESoundType.SFX);

        }


    }

    private void AttackHandle(CustomEvent @event)
    {

        Debug.Log(@event);

        if (@event == null) return;

        if(@event.StringValue == "Attack1")
        {

            Managers.SoundManager.PlaySound(AddressTable.SoundAddress("Player_Attack_1"), ESoundType.SFX);

        }
        else if(@event.StringValue == "Attack2")
        {

            Managers.SoundManager.PlaySound(AddressTable.SoundAddress("Player_Attack_2"), ESoundType.SFX);

        }
        else if(@event.StringValue == "Relay")
        {

            Managers.SoundManager.PlaySound(AddressTable.SoundAddress("Player_Relay"), ESoundType.SFX, true);

        }
        else if(@event.StringValue == "EndRelay")
        {

            Managers.SoundManager.StopLoopSFX(AddressTable.SoundAddress("Player_Relay"));

        }

    }

    private void MoveHandle(CustomEvent @event)
    {

        if(@event.StringValue == "Start")
        {

            Managers.SoundManager.PlaySound(AddressTable.SoundAddress("Player_Walk"), ESoundType.SFX, true);

        }
        else
        {

            Managers.SoundManager.StopLoopSFX(AddressTable.SoundAddress("Player_Walk"));

        }

    }

    private void JumpHandle(CustomEvent @event)
    {

        Managers.SoundManager.PlaySound(AddressTable.SoundAddress("Player_Jump"), ESoundType.SFX);

    }

}
