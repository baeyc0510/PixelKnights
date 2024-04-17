/*
 * Class: UI_EventHandler
 * Author: Yuchan Bae
 * Created: 2024년 4월 17일 수요일
 * Description: (Write DESCRIPTION)
 */
using System;
using UnityEngine;
using UnityEngine.EventSystems;
namespace UI
{
    public class UI_EventHandler : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        public event Action<PointerEventData> OnClickHandler = null;
        public event Action<PointerEventData> OnPointerDownHandler = null;
        public event Action<PointerEventData> OnPointerUpHandler = null;
        public event Action<PointerEventData> OnDragHandler = null;
        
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
    }
}