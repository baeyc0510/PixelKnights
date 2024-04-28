/*
 * Class: UI_EventHandler
 * Author: Yuchan Bae
 * Created: 2024년 4월 17일 수요일
 * Description: 마우스 UI 이벤트 핸들러
 */
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using Utils;

namespace UI
{
    public class UI_EventHandler : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler, IDragHandler, IPointerEnterHandler, IPointerExitHandler
    {
        public event Action<PointerEventData> OnClickHandler = null;
        public event Action<PointerEventData> OnPointerDownHandler = null;
        public event Action<PointerEventData> OnPointerUpHandler = null;
        public event Action<PointerEventData> OnDragHandler = null;
        public event Action<PointerEventData> OnPointerEnterHandler = null;
        public event Action<PointerEventData> OnPointerExitHandler = null;
        
        public void OnPointerClick(PointerEventData eventData)
        {
            OnClickHandler?.Invoke(eventData);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            OnPointerDownHandler?.Invoke(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            OnPointerUpHandler?.Invoke(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            OnDragHandler?.Invoke(eventData);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            OnPointerEnterHandler?.Invoke(eventData);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            OnPointerExitHandler?.Invoke(eventData);
        }
        
        public static void BindEvent(GameObject go, Action<PointerEventData> action = null,
            EUIEventType eventType = EUIEventType.Click)
        {
            UI_EventHandler eventHandler = go.AddOrGetComponent<UI_EventHandler>();
        
            switch (eventType)
            {
                case EUIEventType.Click:
                    eventHandler.OnClickHandler -= action;
                    eventHandler.OnClickHandler += action;
                    break;
                case EUIEventType.PointerDown:
                    eventHandler.OnPointerDownHandler -= action;
                    eventHandler.OnPointerDownHandler += action;
                    break;
                case EUIEventType.PointerUp:
                    eventHandler.OnPointerUpHandler -= action;
                    eventHandler.OnPointerUpHandler += action;
                    break;
                case EUIEventType.Drag:
                    eventHandler.OnDragHandler -= action;
                    eventHandler.OnDragHandler += action;
                    break;
                case EUIEventType.PointerEnter :
                    eventHandler.OnPointerEnterHandler -= action;
                    eventHandler.OnPointerEnterHandler += action;
                    break;
                case EUIEventType.PointerExit :
                    eventHandler.OnPointerExitHandler -= action;
                    eventHandler.OnPointerExitHandler += action;
                    break;
            }
        }
    }
}