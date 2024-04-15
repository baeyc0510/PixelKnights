/*
 * Class: UIBase
 * Author: Yuchan Bae
 * Created: 2024년 4월 1일 월요일
 * Description: UI의 Base 클래스
 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIBase : MonoBehaviour
{
    protected T GetChildComponent<T>(string child) where T : MonoBehaviour
    {
        Transform childTransform = transform.Find(child);
        
        if (childTransform != null)
        {
            T comp = childTransform.GetComponent<T>();

            if (comp != null)
            {
                return comp;
            }
        }

        return null;
    }
}
