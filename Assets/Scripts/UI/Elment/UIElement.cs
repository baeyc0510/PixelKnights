/*
* Class: UIElment
* Author: 최대원
* Created: 2024년 4월 16일 화요일
* Description: UI 요소의 기본 클래스
*/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIElement : MonoBehaviour
{

    /// <summary>
    /// 요소의 부모
    /// </summary>
    public UIElement Parent {  get; private set; }

    /// <summary>
    /// 요소의 자식
    /// </summary>
    public List<UIElement> Childrens { get; private set; }

    /// <summary>
    /// 요소를 스폰한다
    /// </summary>
    /// <param name="parent">요소의 부모</param>
    public void SpanwElement(UIElement parent)
    {

        Parent = parent;
        transform.SetParent(parent.transform);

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
    /// 요소를 복제한다
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="element">복제 할 요소</param>
    public void CloneElement<T>(T element) where T : UIElement
    {

        var clone = Instantiate(element);
        
        AddElement(clone);
        clone.SpanwElement(this);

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
    /// 요소를 제거한다
    /// </summary>
    /// <param name="element">제거할 요소</param>
    public void RemoveElement(UIElement element)
    {

        Childrens.Remove(element);
        element.transform.SetParent(null);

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

}