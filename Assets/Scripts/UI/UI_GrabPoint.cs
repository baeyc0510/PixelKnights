/*
 * Class: UI_GrabPoint
 * Author: Yuchan Bae
 * Created: 2024년 5월 9일 목요일
 * Description: UI를 마우스로 드래그하여 옮길 수 있도록 하는 GrabPoint
 */

using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UI
{
    public class UI_GrabPoint : UIBase
    {
        private RectTransform _rootTransform;
        
        protected override void Awake()
        {
            base.Awake();
            if (transform.parent != null && transform.parent != Root.transform)
            {
                _rootTransform = transform.parent.GetComponent<RectTransform>();
            }
            UI_EventHandler.BindEvent(gameObject,OnDrag,EUIEventType.Drag);
        }

        private void OnDrag(PointerEventData eventData)
        {
            if ( _rootTransform == null)
            {
                return;
            }
            
            Vector2 newPosition = _rootTransform.anchoredPosition + eventData.delta / RootCanvas.scaleFactor;

            Vector3[] corners = new Vector3[4];
            _rootTransform.GetWorldCorners(corners);
            float width = corners[2].x - corners[0].x;
            float height = corners[2].y - corners[0].y;

            float clampedX = Mathf.Clamp(newPosition.x, CanvasRectTransform.rect.min.x + width / 2, CanvasRectTransform.rect.max.x - width / 2);
            float clampedY = Mathf.Clamp(newPosition.y, CanvasRectTransform.rect.min.y + height / 2, CanvasRectTransform.rect.max.y - height / 2);

            _rootTransform.anchoredPosition = new Vector2(clampedX, clampedY);
        }
    }
}