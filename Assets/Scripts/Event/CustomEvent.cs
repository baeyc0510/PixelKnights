/*
 * Class: CustomEvent
 * Author: Yuchan Bae
 * Created: 오후 2:20:39
 * Description: (Write DESCRIPTION)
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
        public GameObject OptionalObject;
    }
}