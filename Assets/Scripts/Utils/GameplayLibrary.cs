/*
 * Class: GameplayLibrary
 * Author: Yuchan Bae
 * Created: 2024년 3월 30일 토요일
 * Description: Gameplay 관련 유틸 함수 라이브러리
 */

using System;
using System.Collections;
using System.Collections.Generic;
using Item;
using UnityEngine;
using VFX;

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

    public static T SpawnFromTypeName<T>(Vector3 position) where T : UnityEngine.Object
    {
        return Managers.ObjectManager.SpawnPrefabFromTypeName<T>(position);
    }

    public static GameObject SpawnPrefab(string prefabName, Vector3 position)
    {
        return Managers.ObjectManager.SpawnPrefab(prefabName, position);
    }

    public static void GetObjectsByName(string nameToFind, List<GameObject> objects)
    {
        Managers.ObjectManager.GetObjectsByName(nameToFind,objects);
    }

    public static void GetObjectsByName<T>(string nameToFind,List<T> objects)
    {
        Managers.ObjectManager.GetObjectsByName<T>(nameToFind,objects);
    }

    public static GameObject InstantiatePrefab(string key, Transform parent = null, bool keepInMemory = false)
    {
        return Managers.ObjectManager.InstantiatePrefab(key, parent, keepInMemory);
    }

    public static SceneItemObject SpawnItem(int itemId,Vector3 position)
    {
        ItemData itemData = Managers.AssetManager.GetItemData(itemId);
        
        if (itemData != null)
        {
            return Managers.ObjectManager.Spawn<SceneItemObject>(position, itemData.ItemName);
        }

        return null;
    }
    // ~ End Object Manager Interface

    public static VFXComponent SpawnVFX(GameObject vfxPrefab, Vector3 position)
    {
        GameObject root = GameObject.Find("VFX_Root"); 
        if (root == null)
        {
            root = new GameObject { name ="VFX_Root"};
        }
        
        if (vfxPrefab != null)
        {
            GameObject go = GameObject.Instantiate(vfxPrefab);
            go.transform.SetParent(root.transform);
            go.transform.position = position;
            
            VFXComponent vfxComponent = go.GetComponent<VFXComponent>();
            
            if (vfxComponent == null)
            {
                Destroy(go);
                return null;
            }

            return vfxComponent;
        }

        return null;
    }
    
    public static VFXComponent SpawnVFX(GameObject vfxPrefab, Transform parent)
    {
        if (vfxPrefab != null)
        {
            Transform root = parent.transform.Find("VFX_Root");
            if (root == null)
            {
                GameObject rootObject = new GameObject { name ="VFX_Root"};
                root = rootObject.transform;
                root.SetParent(parent);
            }
            
            GameObject go = GameObject.Instantiate(vfxPrefab);
            go.transform.SetParent(root);
            go.transform.position = parent.position;

            VFXComponent vfxComponent = go.GetComponent<VFXComponent>();
            
            if (vfxComponent == null)
            {
                Destroy(go);
                return null;
            }

            return vfxComponent;
        }

        return null;
    }
  
}
