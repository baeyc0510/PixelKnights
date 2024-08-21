/*
 * Class: UI_CloseButton
 * Author: Yuchan Bae
 * Created: 2024년 5월 9일 목요일
 * Description: (Write DESCRIPTION)
 */

using Sound;
using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UI
{
    public class UI_CloseButton : UIBase
    {
        private Transform _parentTransform;
        [SerializeField] private ESoundName _closeSound = ESoundName.UI_Close;
        protected override void Awake()
        {
            base.Awake();
            _parentTransform = transform.parent;
            UI_EventHandler.BindEvent(gameObject,OnClicked,EUIEventType.Click);
        }
        
        protected virtual void OnClicked(PointerEventData eventData)
        {
            if (_parentTransform != null && _parentTransform != Root.transform)
            {
                _parentTransform.gameObject.SetActive(false);
                Managers.SoundManager.PlaySound(_closeSound);
            }
        }
    }
}