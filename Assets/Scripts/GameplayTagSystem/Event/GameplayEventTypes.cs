/*
 * Class: GameplayEventTypes
 * Author: Yuchan Bae
 * Created: 2024년 8월 26일 월요일
 * Description: (Write DESCRIPTION)
 */

using System;

namespace GameplayTagSystem.Event
{
    public struct GameplayEvent
    {
        public GameplayTag EventTag;
        public object Instigator;
        public object Target;
        public object OptionalObject;

        public GameplayEvent(GameplayTag eventTag, object instigator = null, object target = null, object optionalObject = null)
        {
            EventTag = eventTag;
            Instigator = instigator;
            Target = target;
            OptionalObject = optionalObject;
        }
    }

    public class UnregisterEventHandle
    {
        public GameplayTag EventTag { get; private set; }
        private Action _unregisterAction;
        
        public UnregisterEventHandle()
        {
            EventTag = new GameplayTag();
        }
        public UnregisterEventHandle(GameplayTag eventTag, Action unregisterAction)
        {
            EventTag = eventTag;
            _unregisterAction = unregisterAction;
        }
        
        public void Invoke()
        {
            _unregisterAction?.Invoke();
            _unregisterAction = null;
        }
    }
}