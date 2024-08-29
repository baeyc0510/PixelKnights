/*
 * Class: GameplayEventManager
 * Author: Yuchan Bae
 * Created: 2024년 8월 27일 화요일
 * Description: (Write DESCRIPTION)
 */

using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameplayTagSystem.Event
{
    public class GameplayEventManager
    {
        // Singleton
        private static GameplayEventManager _instance;
        public static GameplayEventManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new GameplayEventManager();
                }
                return _instance;
            }
        }

        private Dictionary<GameObject, GameplayEventHandler> _cachedHandlers =
            new Dictionary<GameObject, GameplayEventHandler>();

        /// <summary>
        /// Receiver에 EventTag에 해당하는 이벤트를 기다리는 콜백을 등록하고, 등록을 해제하는 핸들 반환
        /// </summary>
        public static UnregisterEventHandle WaitGameplayEvent(GameObject receiver, GameplayTag eventTag, Action<GameplayEvent> callback)
        {
            if (receiver == null)
            {
                return new UnregisterEventHandle();
            }
            GameplayEventHandler handler = GetGameplayEventHandler(receiver);
            return handler.RegisterEvent(eventTag, callback);
        }

        /// <summary>
        /// Receiver에 이벤트 발생을 알림
        /// </summary>
        public static void SendGameplayEvent(GameObject receiver, GameplayEvent eventData)
        {
            if (receiver == null)
            {
                return;
            }
            GameplayEventHandler handler = GetGameplayEventHandler(receiver);
            handler.NotifyEvent(eventData);
        }

        /// <summary>
        /// Receiver의 GameplayEventHandler를 얻음.
        /// </summary>
        public static GameplayEventHandler GetGameplayEventHandler(GameObject receiver)
        {
            if (receiver == null)
            {
                return null;
            }

            if (!Instance._cachedHandlers.TryGetValue(receiver,out var handler))
            {
                handler = receiver.GetComponent<GameplayEventHandler>();
                if (handler == null)
                {
                    handler = receiver.AddComponent<GameplayEventHandler>();
                }
                Instance._cachedHandlers.Add(receiver,handler);
            }

            return handler;
        }

        public static void RemoveCache(GameObject receiver)
        {
            Instance._cachedHandlers.Remove(receiver);
        }
    }
}