/*
 * Class: UIBase
 * Author: Yuchan Bae
 * Created: 2024년 4월 1일 월요일
 * Description: UI의 Base 클래스
 */

using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Utils;

namespace UI
{
    public enum EUIEventType
    {
        Click,
        PointerDown,
        PointerUp,
        Drag,
        PointerEnter,
        PointerExit
    }

    public class UIBase : MonoBehaviour
    {
        public static GameObject Root
        {
            get
            {
                GameObject root = GameObject.Find("UI_Root");
                if (root == null)
                {
                    root = new GameObject { name = "UI_Root" };
                    root.AddOrGetComponent<Canvas>();
                    root.AddOrGetComponent<CanvasScaler>();
                    root.AddOrGetComponent<GraphicRaycaster>();
                }
                
                return root;
            }
        }
    
        public T GetChildComponent<T>(string child) where T : MonoBehaviour
        {
            Transform childTransform = transform.Find(child);
        
            if (childTransform != null)
            {
                return childTransform.gameObject.AddOrGetComponent<T>();
            }
        
            return null;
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