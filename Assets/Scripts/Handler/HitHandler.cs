/*
* Class: HitHandler
* Author: 최대원
* Created: 2024년 5월 30일 목요일
* Description: 피격 핸들러
*/

using AbilitySystem;
using CustomEvents;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class HitHandler : MonoBehaviour
{

    [SerializeField] private UnityEvent _event;

    private AbilitySystemComponent _ownerASC;

    private void Start()
    {
        
        _ownerASC = GetComponent<AbilitySystemComponent>();
        _ownerASC.RegisterWaitEvent(EEventNames.Hit, HandleHit);

    }

    private void HandleHit(CustomEvent @event)
    {

        _event?.Invoke();

    }

}
