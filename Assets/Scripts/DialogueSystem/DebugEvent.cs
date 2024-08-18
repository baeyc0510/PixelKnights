/*
 * Class: DebugEvent
 * Author: Yuchan Bae
 * Created: 2024년 8월 13일 화요일
 * Description: (Write DESCRIPTION)
 */
using UnityEngine;
using CustomEvents;

namespace DialogueSystem
{
    [CreateAssetMenu(fileName = "DebugEvent", menuName = "Events/Debug/DebugEvent")]
    public class DebugEvent : CustomEvent
    {
        public override void TriggerEvent(GameObject instigator = null)
        {
            base.TriggerEvent();
            Debug.Log("디버그 이벤트 트리거");
        }
    }
}