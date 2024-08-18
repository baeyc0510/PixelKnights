using CustomEvents;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TimeStopEvent", menuName = "Events/Time/TimeStop")]
public class TimeStopEvent : CustomEvent
{

    [SerializeField] private float _stopDurtaion = 0.5f;

    public override void TriggerEvent(GameObject instigator = null)
    {
        Managers.Gameplay.StartCoroutine(TimeSetCo());
    }

    private IEnumerator TimeSetCo()
    {

        Time.timeScale = 0;
        yield return new WaitForSecondsRealtime(_stopDurtaion);
        Time.timeScale = 1;

    }

}
