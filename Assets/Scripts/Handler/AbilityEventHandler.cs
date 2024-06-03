/*
* Class: AbilityEventHandler
* Author: 최대원
* Created: 2024년 6월 02일 일요일
* Description: 어빌리티 이벤트 핸들러
*/

using AbilitySystem;
using CustomEvents;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AbilityEventHandler : MonoBehaviour
{

    [Serializable]
    public class EventObject : IDisposable
    {

        public EEventNames EventTag;
        public UnityEvent<CustomEvent> Event;
        public Action DisposCallback;

        public void Handle(CustomEvent @event)
        {

            Event?.Invoke(@event);

        }

        public void Dispose()
        {

            DisposCallback?.Invoke();

        }

    }

    [SerializeField] private List<EventObject> _handleEvents = new List<EventObject>();

    private AbilitySystemComponent _ownerASC;

    private void Start()
    {

        _ownerASC = GetComponent<AbilitySystemComponent>();

        foreach (var evt in _handleEvents)
        {

            evt.DisposCallback = _ownerASC.RegisterWaitEvent(evt.EventTag, evt.Handle);

        }

    }

    private void OnDestroy()
    {
        
        if(_ownerASC != null)
        {

            foreach(var item in _handleEvents)
            {

                item.Dispose();

            }

        }

    }

}
