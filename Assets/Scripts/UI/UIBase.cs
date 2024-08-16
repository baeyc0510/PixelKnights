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
        private static Canvas _rootCanvas;
        private static RectTransform _canvasRectTransform;

        protected virtual void Awake()
        {
        }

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

        protected Canvas RootCanvas
        {
            get
            {
                if (_rootCanvas == null)
                {
                    _rootCanvas = Root.GetComponent<Canvas>();
                }

                return _rootCanvas;
            }
        }

        protected RectTransform CanvasRectTransform
        {
            get
            {
                if (_canvasRectTransform == null)
                {
                    _canvasRectTransform = Root.GetComponent<RectTransform>();
                }

                return _canvasRectTransform;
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

        // 아이템 설명 UI가 캔버스 밖으로 나가지 않도록 위치를 클램핑하는 함수
        protected Vector2 ClampToCanvas(Vector2 positionToClamp, RectTransform rectTransformToClamp)
        {
            float clampedX = Mathf.Clamp(positionToClamp.x, CanvasRectTransform.rect.min.x + rectTransformToClamp.rect.width / 2, CanvasRectTransform.rect.max.x - rectTransformToClamp.rect.width / 2);
            float clampedY = Mathf.Clamp(positionToClamp.y, CanvasRectTransform.rect.min.y + rectTransformToClamp.rect.height / 2, CanvasRectTransform.rect.max.y - rectTransformToClamp.rect.height / 2);

            return new Vector2(clampedX, clampedY);
        }
    }
}