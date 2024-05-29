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

    }

    private void JumpHandle(CustomEvent @event)
    {

        Managers.SoundManager.PlaySound(AddressTable.SoundAddress("Player_Jump"), ESoundType.SFX);

    }

}
