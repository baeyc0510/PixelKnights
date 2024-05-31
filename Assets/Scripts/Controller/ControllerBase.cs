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
using UnityEngine;

namespace Controller
{
    public class ControllerBase : MonoBehaviour
    {
        protected CharacterBase Character = null;

        protected virtual void Awake()
        {
            Character = gameObject.GetComponent<CharacterBase>();
            if (Character == null)
            {
                return;
            }
            Character.SetController(this);
        }

        protected virtual void Start()
        {
            Character.GiveDefaultAbilities();
        }

        public void TriggerAnimEvent(AnimationEvent animEvent)
        {
            CustomEvent customEvent = animEvent.objectReferenceParameter as CustomEvent;
            
            if (customEvent != null)
            {
                customEvent.TriggerEvent();
            }
        }
    }
}