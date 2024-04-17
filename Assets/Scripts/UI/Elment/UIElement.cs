/*
* Class: UIElment
* Author: 최대원
* Created: 2024년 4월 16일 화요일
* Description: UI 요소의 기본 클래스
*/
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

/// <summary>
/// 마우스 클릭 관련 이벤트에 사용
/// </summary>
/// <param name="inputBtn">버튼</param>
public delegate void UIElementMouseEvent(PointerEventData.InputButton inputBtn);

[DisallowMultipleComponent]
public class UIElement : MonoBehaviour, 
    IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
{

    /// <summary>
    /// 클릭 되었을 때
    /// </summary>
    public event UIElementMouseEvent OnMouseDown;

    /// <summary>
    /// 클릭을 때었을 때
    /// </summary>
    public event UIElementMouseEvent OnMouseUp;

    /// <summary>
    /// 포인터가 위로 올라갔을때
    /// </summary>
    public event Action OnMouseEnter;

    /// <summary>
    /// 포인터가 위에서 사라졌을때
    /// </summary>
    public event Action OnMouseExit;

    [SerializeField] protected UnityEvent<int> _mouseDown;
    [SerializeField] protected UnityEvent<int> _mouseUp;
    [SerializeField] protected UnityEvent _mouseEnter;
    [SerializeField] protected UnityEvent _mouseExit;
    
    /// <summary>
    /// 자신이 가지고 있는 컴포넌트들
    /// </summary>
    protected Dictionary<Type, UIElementComponent> _componentContainer = new();
    
    /// <summary>
    /// 현재 스폰여부
    /// </summary>
    protected bool _isSpawn;

    /// <summary>
    /// 요소의 부모
    /// </summary>
    public UIElement Parent {  get; private set; }

    /// <summary>
    /// 요소의 자식
    /// </summary>
    public List<UIElement> Childrens { get; private set; }

    protected virtual void Awake()
    {
        
        var compos = GetComponents<UIElementComponent>();

        foreach(var item in compos)
        {

            _componentContainer.Add(item.GetType(), item);

        }

    }

    protected virtual void Start()
    {

        if (!_isSpawn && transform.parent != null)
        {

            if(transform.parent.TryGetComponent<UIElement>(out var compo))
            {

                compo.SpanwElement(this);

            }

        }

    }

    /// <summary>
    /// 요소를 스폰한다
    /// </summary>
    /// <param name="parent">요소의 부모</param>
    public void SpanwElement(UIElement parent)
    {

        SpanwElement(parent, Vector3.zero, Quaternion.identity);

    }

    /// <summary>
    /// 요소를 스폰한다
    /// </summary>
    /// <param name="parent">요소의 부모</param>
    /// <param name="localPosition">요소의 위치</param>
    /// <param name="localRotaition">요소의 회전</param>
    public void SpanwElement(UIElement parent, Vector3 localPosition, Quaternion localRotaition)
    {

        if (_isSpawn) return;

        Parent = parent;
        transform.SetParent(parent.transform);
        transform.localPosition = localPosition;
        transform.localRotation = localRotaition;

        _isSpawn = true;

    }


    /// <summary>
    /// 요소를 추가한다
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="element">추가 할 요소</param>
    public void AddElement<T>(T element) where T : UIElement
    {

        element.SpanwElement(this);
        Childrens.Add(element);

    }

    /// <summary>
    /// 요소에 컴포넌트를 추가한다
    /// </summary>
    /// <typeparam name="T">추가 할 컴포넌트의 타입</typeparam>
    public void AddElementComponent<T>() where T : UIElementComponent
    {

        if (CheckComponent<T>() == false)
        {

            var compo = gameObject.AddComponent<T>();
            _componentContainer.Add(typeof(T), compo);

        }

    }

    /// <summary>
    /// 요소를 복제한다
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="element">복제 할 요소</param>
    /// <returns>복제된 요소</returns>
    public T CloneElement<T>(T element) where T : UIElement
    {

        var clone = Instantiate(element);
        
        AddElement(clone);
        clone.SpanwElement(this);

        return clone;

    }

    /// <summary>
    /// 자신의 자식들 중 타입과 같은 요소를 찾는다
    /// </summary>
    /// <typeparam name="T">찾을 타입</typeparam>
    /// <returns>찾은 요소들</returns>
    public List<T> QueryElement<T>() where T : UIElement
    {

        var list = new List<T>();

        foreach(var element in Childrens)
        {

            var q = element as T;

            if(q != null)
            {

                list.Add(q);

            }

        }

        return list;

    }

    /// <summary>
    /// 자식들중 타입과 같은 컴포넌트를 가지고 있는 오브젝트를 찾는다
    /// </summary>
    /// <typeparam name="T">찾을 타입</typeparam>
    /// <returns>찾은 요소들</returns>
    public List<T> QueryElementComponent<T>() where T : UIElementComponent
    {

        var list = new List<T>();

        foreach (var element in Childrens)
        {

            if (element.CheckComponent<T>(out T compo))
            {

                list.Add(compo);

            }

        }

        return list;

    }

    /// <summary>
    /// 요소의 이름으로 요소를 찾는다
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="name">요소의 이름</param>
    /// <returns>찾은 요소</returns>
    public T FindElement<T>(string name) where T : UIElement
    {

        var element = Childrens.Find(x => x.name == name);

        if (element == null) return null;

        return element as T;

    }

    /// <summary>
    /// 자신이 가지고 있는 컴포넌트를 가져온다
    /// </summary>
    /// <typeparam name="T">컴포넌트의 타입</typeparam>
    /// <returns>컴포넌트</returns>
    public T GetElementComponent<T>() where T : UIElementComponent
    {

        if(_componentContainer.TryGetValue(typeof(T), out var compo))
        {

            return compo as T;

        }

        return null;

    }


    /// <summary>
    /// 자신이 T와 같은 컴포넌트를 가지고 있는지 검사한다
    /// </summary>
    /// <typeparam name="T">타입</typeparam>
    public bool CheckComponent<T>() where T : UIElementComponent
    {

        return _componentContainer.ContainsKey(typeof(T));

    }

    /// <summary>
    /// 자신이 T와 같은 컴포넌트를 가지고 있는지 검사한다
    /// </summary>
    /// <typeparam name="T">타입</typeparam>
    public bool CheckComponent<T>(out T component) where T : UIElementComponent
    {

        var result = _componentContainer.TryGetValue(typeof(T), out var compo);

        component = compo as T;

        return result;

    }

    /// <summary>
    /// 요소를 제거한다
    /// </summary>
    /// <param name="element">제거할 요소</param>
    public void RemoveElement(UIElement element)
    {

        Childrens.Remove(element);
        element.transform.SetParent(null);

    }

    /// <summary>
    /// 요소의 컴포넌트를 제거한다
    /// </summary>
    public void RemoveElementComponent<T>() where T : UIElementComponent
    {

        if(CheckComponent<T>(out var compo))
        {

            _componentContainer.Remove(typeof(T));
            Destroy(compo);

        }

    }

    /// <summary>
    /// 요소를 파괴한다
    /// </summary>
    public void Destroy()
    {

        if(Parent != null)
        {

            Parent.RemoveElement(this);

        }

        Destroy(gameObject);

    }


    /// <summary>
    /// 자신의 모든 자식요소를 제거한다
    /// </summary>
    public void Clear()
    {

        foreach(var item in Childrens)
        {

            Destroy(item.gameObject);

        }

        Childrens.Clear();

    }

    /// <summary>
    /// IPointerDownHandler에서 상속됨
    /// </summary>
    /// <param name="eventData"></param>
    public void OnPointerDown(PointerEventData eventData)
    {

        _mouseDown?.Invoke((int)eventData.button);
        OnMouseDown?.Invoke(eventData.button);

    }

    /// <summary>
    /// IPointerUpHandler에서 상속됨
    /// </summary>
    /// <param name="eventData"></param>
    public void OnPointerUp(PointerEventData eventData)
    {

        _mouseUp?.Invoke((int)eventData.button);
        OnMouseUp?.Invoke(eventData.button);

    }

    /// <summary>
    /// IPointerEnterHandler에서 상속됨
    /// </summary>
    /// <param name="eventData"></param>
    public void OnPointerEnter(PointerEventData eventData)
    {

        _mouseEnter?.Invoke();
        OnMouseEnter?.Invoke();

    }

    /// <summary>
    /// IPointerExitHandler에서 상속됨
    /// </summary>
    /// <param name="eventData"></param>
    public void OnPointerExit(PointerEventData eventData)
    {

        _mouseExit?.Invoke();
        OnMouseExit?.Invoke();

    }

}