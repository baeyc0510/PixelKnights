/*
 * Class: Manager_Object
 * Author: Yuchan Bae
 * Created: 2024년 4월 1일 월요일
 * Description: 오브젝트의 Spawn과 Despawn, 오브젝트풀을 관리하는 매니저 클래스
 */

using System;
using System.Collections.Generic;
using System.Linq;
using AbilitySystem.Ability;
using UnityEngine;
using Object = UnityEngine.Object;

// 월드 내 오브젝트들의 참조와 오브젝트풀을 관리
public class Manager_Object
{
    private Dictionary<string, HashSet<GameObject>> _objects = new Dictionary<string, HashSet<GameObject>>();

    public T Spawn<T>(Vector3 position,Transform parent = null, string name = null, bool keepInMemory = false) where T : MonoBehaviour
    {
        if (name == null)
        {
            name = typeof(T).Name;
        }

        GameObject go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = position;
        go.AddComponent<T>();

        if (keepInMemory)
        {
            RegisterGameObject(name,go);
        }

        return go.GetComponent<T>();
    }
    public T SpawnPrefabFromTypeName<T>(Vector3 position) where T : UnityEngine.Object
    {
        string prefabName = typeof(T).Name;
        GameObject go = InstantiatePrefab(prefabName,null,true);
        go.transform.position = position;
        
        T instance =  go.GetComponent<T>();
        
        return instance;
    }

    public GameObject SpawnPrefab(string prefabName, Vector3 position)
    {
        GameObject go = InstantiatePrefab(prefabName,null,true);
        go.transform.position = position;
        return go;
    }


    public void GetObjectsByName(string nameToFind, List<GameObject> objects)
    {
        objects.Clear();
        
        if (_objects.TryGetValue(nameToFind, out var outSet))
        {
            objects = outSet.ToList();
        }
    }

    public void GetObjectsByName<T>(string nameToFind, List<T> objects)
    {
        if (_objects.TryGetValue(nameToFind, out var outSet))
        {
            foreach (GameObject go in outSet)
            {
                T instance = go.GetComponent<T>();
                if (instance != null)
                {
                    objects.Add(instance);
                }
            }
        }
    }

    public void DestroyObject(GameObject go)
    {
        if (_objects.TryGetValue(go.name, out var outSet))
        {
            outSet.Remove(go);
        }
        
        GameObject.Destroy(go);
    }
    
    
    private void RegisterGameObject(string objectName, GameObject go)
    {
        if (_objects.TryGetValue(objectName, out HashSet<GameObject> value))
        {
            value.Add(go);
        }
        else
        {
            HashSet<GameObject> newSet = new HashSet<GameObject>();
            newSet.Add(go);
            _objects.Add(objectName,newSet);
        }
    }
    
    // 프리팹 인스턴싱을 위한 함수
    public GameObject InstantiatePrefab(string key, Transform parent = null, bool keepInMemory = false)
    {
        GameObject prefab = Managers.AssetManager.GetLoadedAsset<GameObject>(key);
        
        if (prefab == null)
        {
            Managers.AssetManager.LoadSynchronous<GameObject>(key);
            prefab = Managers.AssetManager.GetLoadedAsset<GameObject>(key);
            
            if (prefab == null)
            {
                Debug.LogError($"Failed to load prefab : {key}");
                return null;
            }
        }

        GameObject go = Object.Instantiate(prefab, parent);
        go.name = prefab.name;

        if (keepInMemory)
        {
            RegisterGameObject(prefab.name,go);
        }
        
        return go;
    }

    public T Instantiate<T>(string key) where T : Object
    {
        Object obj = Managers.AssetManager.GetLoadedAsset<Object>(key);
        
        if (obj == null)
        {
            Managers.AssetManager.LoadSynchronous<Object>(key);
            obj = Managers.AssetManager.GetLoadedAsset<Object>(key);
            
            if (obj == null)
            {
                Debug.LogError($"Failed to load prefab : {key}");
                return null;
            }
        }

        Object instance = Object.Instantiate(obj);
        instance.name = obj.name;
        
        return instance as T;
    }
}