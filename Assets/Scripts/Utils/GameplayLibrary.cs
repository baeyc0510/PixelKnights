/*
 * Class: GameplayLibrary
 * Author: Yuchan Bae
 * Created: 2024년 3월 30일 토요일
 * Description: Gameplay 관련 유틸 함수 라이브러리
 */

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameplayLibrary
{
    // 애니메이션 이름에 해당하는 클립의 길이를 관한
    public static float GetAnimLength(Animator animator, string animationName)
    {
        if (animator != null)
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
        }
        return 0;
    }
    
    // 애니메이션이 재생중인지를 애니메이션 이름을 통해 확인하여 반환
    public static bool IsAnimPlaying(Animator animator, string animationName)
    {
        if (animator != null)
        {
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            return stateInfo.IsName(animationName);    
        }
        
        return false;
        //int animationHash = Animator.StringToHash("Base Layer." + animationName);
        //return stateInfo.shortNameHash == animationHash;
    }
    
    // ~ Begin Object Manager Interface
    public static void Destroy(GameObject go)
    {
        Managers.ObjectManager.DestroyObject(go);
    }

    public static T Spawn<T>(Vector3 position) where T : UnityEngine.Object
    {
        return Managers.ObjectManager.Spawn<T>(position);
    }

    public static GameObject Spawn(string prefabName, Vector3 position)
    {
        return Managers.ObjectManager.Spawn(prefabName, position);
    }

    public static void GetObjectsByTag(string nameToFind, List<GameObject> objects)
    {
        Managers.ObjectManager.GetObjectsByName(nameToFind,objects);
    }

    public static void GetObjectsByTag<T>(string nameToFind,List<T> objects)
    {
        Managers.ObjectManager.GetObjectsByName<T>(nameToFind,objects);
    }

    public static GameObject InstantiatePrefab(string key, Transform parent = null, bool keepInMemory = false)
    {
        return Managers.ObjectManager.InstantiatePrefab(key, parent, keepInMemory);
    }
    
    // ~ End Object Manager Interface
    
  
}
