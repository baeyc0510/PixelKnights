/*
 * Class: CustomEvent
 * Author: Yuchan Bae
 * Created: 오후 2:20:39
 * Description: CustomEvent ScriptableObject, 발생한 이벤트에 대한 정보를 담는다.
 */

using UnityEngine;

namespace Utils
{
    [CreateAssetMenu(fileName = "CustomEvent", menuName = "AbilitySystem/CustomEvent", order = 0)]
    public class CustomEvent : ScriptableObject
    {
        public string EventName;
        public string StringValue;
        public float FloatValue;
        public int IntValue;
        public UnityEngine.Object OptionalObject;

        /// <summary>
        /// 이벤트 처리 로직 구현부
        /// </summary>
        protected void TriggerEvent()
        {
            
        }
    }
}