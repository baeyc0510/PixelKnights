/*
 * Class: ControllerBase
 * Author: Yuchan Bae
 * Created: 오후 8:31:46
 * Description: 모든 컨트롤러의 베이스 클래스
 */

using System;
using Character;
using Character.Player;
using CustomEvents;
using GameplayTagSystem;
using GameplayTagSystem.Event;
using Sound;
using UnityEngine;

namespace Controller
{
    public class ControllerBase : InitBase
    {
        protected CharacterBase Character = null;
        
        protected override bool Initialize()
        {
            base.Initialize();
            Character = gameObject.GetComponent<CharacterBase>();
            if (Character == null)
            {
                return false;
            }
            Character.SetController(this);
            return true;
        }
        
        /// <summary>
        /// AnimationEvent를 게임오브젝트에 전달. AnimationEvent의 stringParameter는 EventTag의 이름
        /// </summary>
        public virtual void RouteAnimEvent(AnimationEvent animEvent)
        {
            GameplayEvent gameplayEvent =
                new GameplayEvent(new GameplayTag(animEvent.stringParameter), null, null, animEvent);
            GameplayEventManager.SendGameplayEvent(gameObject, gameplayEvent);
        }

        public virtual void SendAnimEvent(EAnimationEvent animEvent)
        {
            GameplayEvent gameplayEvent = new GameplayEvent(new GameplayTag(animEvent.ToString()));
            GameplayEventManager.SendGameplayEvent(gameObject, gameplayEvent);
        }

        public virtual void TriggerCustomEvent(CustomEvent customEvent)
        {
            if (customEvent != null)
            {
                customEvent.TriggerEvent();
            }
        }
    }
}