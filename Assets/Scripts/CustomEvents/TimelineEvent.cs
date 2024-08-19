/*
 * Class: TimelineEvent
 * Author: Yuchan Bae
 * Created: 2024년 8월 18일 일요일
 * Description: (Write DESCRIPTION)
 */

using UnityEngine;
using UnityEngine.Timeline;

namespace CustomEvents
{
    [CreateAssetMenu(fileName = "TimelineEvent", menuName = "Events/Timeline/PlayTimeline")]
    public class TimelineEvent : CustomEvent
    {
        public TimelineAsset TimelineToPlay;

        public override void TriggerEvent(GameObject instigator = null)
        {
            base.TriggerEvent(instigator);
            Managers.Gameplay.GetPlayerController()?.CloseAllUI();
            Managers.Gameplay.PlayTimeline(TimelineToPlay);
        }
    }
}