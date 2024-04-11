/*
 * Class: Extensions
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: (Write DESCRIPTION)
 */

using System;
using System.Collections;
using UnityEngine;

namespace Utils
{
    public static class Extensions
    {
        public static T AddOrGetComponent<T>(this GameObject gameObject) where T : Component
        {
            T component = gameObject.GetComponent<T>();
            if (component == null)
            {
                component = gameObject.AddComponent<T>();
            }
            return component;
        }

        public static Coroutine WaitSeconds(this MonoBehaviour monoBehaviour, float delaySeconds, Action callback)
        {
            return monoBehaviour.StartCoroutine(CoWaitSeconds(delaySeconds, callback));
        }
        
        public static IEnumerator CoWaitSeconds(float delaySeconds, Action callback)
        {
            yield return new WaitForSeconds(delaySeconds);
            callback();
        }
    }
}