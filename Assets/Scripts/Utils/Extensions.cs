/*
 * Class: Extensions
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: (Write DESCRIPTION)
 */

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Utils
{
    public static class Extensions
    {
        private static readonly int StrongTintFade = Shader.PropertyToID("_StrongTintFade");
        private static readonly int StrongTintTint = Shader.PropertyToID("_StrongTintTint");
        private static readonly int PixelOutlineFade = Shader.PropertyToID("_PixelOutlineFade");
        private static readonly int PixelOutlineColor = Shader.PropertyToID("_PixelOutlineColor");
        private static readonly int PixelOutlineWidth = Shader.PropertyToID("_PixelOutlineWidth");
        private static readonly int Brightness = Shader.PropertyToID("_Brightness");

        /// <summary>
        /// 컴포넌트 T가 있을경우 해당 컴포넌트 반환, 없을 경우 T 컴포넌트 추가 후 반환 
        /// </summary>
        /// <typeparam name="T">추가 혹은 찾을 컴포넌트</typeparam>
        /// <returns>컴포넌트</returns>
        public static T AddOrGetComponent<T>(this GameObject gameObject) where T : Component
        {
            T component = gameObject.GetComponent<T>();
            if (component == null)
            {
                component = gameObject.AddComponent<T>();
            }
            return component;
        }
        /// <summary>
        /// 지정한 시간만큼 기다린 후 콜백 함수 실행
        /// </summary>
        /// <param name="delaySeconds">기다릴 시간</param>
        /// <param name="callback">콜백 함수</param>
        /// <returns></returns>
        public static Coroutine WaitSeconds(this MonoBehaviour monoBehaviour, float delaySeconds, Action callback)
        {
            return monoBehaviour.StartCoroutine(CoWaitSeconds(delaySeconds, callback));
        }
        // WaitSeconds에 사용되는 코루틴 함수
        public static IEnumerator CoWaitSeconds(float delaySeconds, Action callback)
        {
            yield return new WaitForSeconds(delaySeconds);
            callback();
        }

        /// <summary>
        /// 애니메이션 이름에 해당하는 클립의 길이를 관한
        /// </summary>
        /// <param name="animationName">애니메이션 이름</param>
        /// <returns></returns>
        public static float GetAnimLength(this Animator animator, string animationName)
        {
            // 애니메이션 클립 길이를 반환
            RuntimeAnimatorController ac = animator.runtimeAnimatorController;
            foreach (AnimationClip clip in ac.animationClips)
            {
                if (clip.name == animationName)
                {
                    return clip.length;
                }
            }    
            return 0;
        }
        /// <summary>
        /// 애니메이션이 재생중인지를 애니메이션 이름을 통해 확인하여 반환
        /// </summary>
        /// <param name="animationName">확인할 애니메이션 이름</param>
        /// <returns></returns>
        public static bool IsAnimPlaying(this Animator animator, string animationName)
        {
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            return stateInfo.IsName(animationName);
        }
        
        public static bool IsValidIndex<T>(this List<T> list, int index)
        {
            return index >= 0 && index < list.Count;
        }

        /// <summary>
        /// 머티리얼 Tint 조정
        /// </summary>
        /// <param name="spriteRenderer"></param>
        /// <param name="fade"></param>
        /// <param name="tint"></param>
        public static void SetTint(this SpriteRenderer spriteRenderer, float fade, Color tint)
        {
            spriteRenderer.material.SetFloat(StrongTintFade,fade);
            spriteRenderer.material.SetColor(StrongTintTint,tint);
        }
        
        public static void SetTintFade(this SpriteRenderer spriteRenderer, float fade)
        {
            spriteRenderer.material.SetFloat(StrongTintFade,fade);
        }

        /// <summary>
        /// 머티리얼 Outline 조정
        /// </summary>
        /// <param name="spriteRenderer"></param>
        /// <param name="fade"></param>
        /// <param name="color"></param>
        /// <param name="width"></param>
        public static void SetOutline(this SpriteRenderer spriteRenderer, float fade, Color color, float width)
        {
            spriteRenderer.material.SetFloat(PixelOutlineFade,fade);
            spriteRenderer.material.SetColor(PixelOutlineColor,color);
            spriteRenderer.material.SetFloat(PixelOutlineWidth,width);
        }
        
        public static void SetOutlineFade(this SpriteRenderer spriteRenderer, float fade)
        {
            spriteRenderer.material.SetFloat(PixelOutlineFade,fade);
        }

        /// <summary>
        /// 머티리얼 밝기 조정
        /// </summary>
        /// <param name="spriteRenderer"></param>
        /// <param name="brightness"></param>
        public static void SetBrightness(this SpriteRenderer spriteRenderer, float brightness)
        {
            spriteRenderer.material.SetFloat(Brightness,brightness);
        }
        
        // MonoBehaviour를 확장하는 GetFirstParentComponent 메서드
        public static T GetFirstParentComponent<T>(this MonoBehaviour mono) where T : Component
        {
            Transform currentTransform = mono.transform.parent;

            while (currentTransform != null)
            {
                T component = currentTransform.GetComponent<T>();
                if (component != null)
                {
                    return component; // 컴포넌트를 찾으면 반환
                }
                currentTransform = currentTransform.parent; // 부모로 올라감
            }

            return null; // 부모 체인에 해당 컴포넌트가 없는 경우 null 반환
        }
    }
}