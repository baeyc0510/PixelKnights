/*
 * Class: GameplayEventReceiver
 * Author: Yuchan Bae
 * Created: 2024년 8월 26일 월요일
 * Description: (Write DESCRIPTION)
 */

using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameplayTagSystem.Event
{
    public class GameplayEventHandler : MonoBehaviour
    {
        private readonly Dictionary<GameplayTag, Action<GameplayEvent>> _eventCallbacks = new Dictionary<GameplayTag, Action<GameplayEvent>>();
        
        /// <summary>
        /// EventTag에 해당하는 이벤트를 기다리는 콜백을 등록하고, 등록을 해제하는 핸들 반환
        /// </summary>
        public UnregisterEventHandle RegisterEvent(GameplayTag eventTag, Action<GameplayEvent> callback)
        {
            if (!_eventCallbacks.ContainsKey(eventTag))
            {
                _eventCallbacks.Add(eventTag,callback);
            }
            else
            {
                _eventCallbacks[eventTag] += callback;
            }   

            return new UnregisterEventHandle(eventTag, ()=>UnRegisterEvent(eventTag, callback));
        }

        /// <summary>
        /// 이벤트 발생을 알림
        /// </summary>
        public void NotifyEvent(GameplayEvent eventData)
        {
            if (_eventCallbacks.TryGetValue(eventData.EventTag,out Action<GameplayEvent> callbacks))
            {
                callbacks?.Invoke(eventData);
            }
        }

        private void UnRegisterEvent(GameplayTag eventTag, Action<GameplayEvent> callback)
        {
            if (_eventCallbacks.TryGetValue(eventTag,out Action<GameplayEvent> callbacks))
            {
                callbacks -= callback;
                if (callbacks == null)
                {
                    _eventCallbacks.Remove(eventTag);
                }
                else
                {
                    _eventCallbacks[eventTag] = callbacks;
                }
            }
        }

        private void OnDisable()
        {
            GameplayEventManager.RemoveCache(gameObject);
        }
    }
}