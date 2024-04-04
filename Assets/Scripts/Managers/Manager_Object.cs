/*
 * Class: Manager_Object
 * Author: Yuchan Bae
 * Created: 2024년 4월 1일 월요일
 * Description: 오브젝트의 Spawn과 Despawn, 오브젝트풀을 관리하는 매니저 클래스
 */
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 월드 내 오브젝트들의 참조와 오브젝트풀을 관리
public class Manager_Object
{
    private Dictionary<string, HashSet<GameObject>> _objects = new Dictionary<string, HashSet<GameObject>>();

    public T Spawn<T>(Vector3 position)
    {
        GameObject go = new GameObject(); // TODO: 리소스 매니저를 통해 T로부터 얻은 Key에 해당하는 프리펩을 instanciate
        T instance =  go.GetComponent<T>();
        
        if (_objects.TryGetValue(go.tag, out HashSet<GameObject> value))
        {
            value.Add(go);
        }
        else
        {
            HashSet<GameObject> newSet = new HashSet<GameObject>();
            newSet.Add(go);
            _objects.Add(go.tag,newSet);
        }
        return instance;
    }

    public GameObject Spawn(GameObject prefab, Vector3 position)
    {
        GameObject go = GameObject.Instantiate(prefab, position, Quaternion.identity);

        if (_objects.TryGetValue(go.tag, out HashSet<GameObject> value))
        {
            value.Add(go);
        }
        else
        {
            HashSet<GameObject> newSet = new HashSet<GameObject>();
            newSet.Add(go);
            _objects.Add(go.tag,newSet);
        }
        
        return go;
    }

    public List<GameObject> GetObjectsByTag(string tagToFind)
    {
        if (_objects.TryGetValue(tagToFind, out var outSet))
        {
            return outSet.ToList();
        }

        return new List<GameObject>();
    }

    public List<T> GetObjectsByTag<T>(string tagToFind)
    {
        List<T> ret = new List<T>();
        
        if (_objects.TryGetValue(tagToFind, out var outSet))
        {
            foreach (GameObject go in outSet)
            {
                T instance = go.GetComponent<T>();
                if (instance != null)
                {
                    ret.Add(instance);
                }
            }
        }

        return ret;
    }

    public void DestroyObject(GameObject go)
    {
        if (_objects.TryGetValue(go.tag, out var outSet))
        {
            outSet.Remove(go);
        }
        
        // TODO: 오브젝트 Pool에 해당하는 객체일 경우 비활성화?
        
        GameObject.Destroy(go);
    }
    
    public GameObject Instantiate(string key, Transform parent = null, bool pooling = false)
    {
        GameObject prefab = Managers.AssetManager.Load<GameObject>(key);
        if (prefab == null)
        {
            Debug.LogError($"Failed to load prefab : {key}");
            return null;
        }

        // if (pooling)
        //     return Managers.Pool.Pop(prefab);

        GameObject go = Object.Instantiate(prefab, parent);
        go.name = prefab.name;

        return go;
    }
}