using AbilitySystem;
using CustomEvents;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class JumpHandler : MonoBehaviour
{

    [SerializeField] private UnityEvent _event;

    private AbilitySystemComponent _ownerASC;

    private void Start()
    {

        _ownerASC = GetComponent<AbilitySystemComponent>();
        _ownerASC.RegisterWaitEvent(EEventNames.Jump, HandleJump);

    }

    private void HandleJump(CustomEvent @event)
    {

        _event?.Invoke();

    }

}
