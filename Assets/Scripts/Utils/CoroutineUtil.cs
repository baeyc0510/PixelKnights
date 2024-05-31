/*
* Class: Class
* Author: 최대원
* Created: 2024년 5월 31일 목요일
* Description: 코루틴 유틸리티
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoroutineUtil : MonoBehaviour 
{

    private static CoroutineUtil _instance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Init()
    {

        GameObject go = new GameObject("@CoroutineUtil");
        _instance = go.AddComponent<CoroutineUtil>();
        DontDestroyOnLoad(go);

    }

    public static Coroutine StartCorution(IEnumerator coroutine, MonoBehaviour owner = null)
    {

        if(owner != null)
        {

            return owner.StartCoroutine(coroutine);

        }
        else
        {

            return _instance.StartCoroutine(coroutine);

        }

    }

}
