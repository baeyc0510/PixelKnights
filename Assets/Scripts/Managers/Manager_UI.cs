/*
 * Class: Manager_UI
 * Author: Yuchan Bae
 * Created: 2024년 4월 1일 월요일
 * Description: UI 매니저 클래스
 */
using System.Collections.Generic;
using UI;
using UnityEngine;
public class Manager_UI
{
    public GameObject GetUI(string name)
    {
        if (UIBase.Root.transform.Find(name) is { } found)
        {
            return found.gameObject;
        }

        return null;
    }

    public T GetUI<T>(Transform parent = null) where T : MonoBehaviour
    {
        if (parent != null && parent.root == UIBase.Root.transform)
        {
            return parent.GetComponentInChildren<T>(true);
        }

        T ret = UIBase.Root.GetComponentInChildren<T>(true);
        return ret;
    }

    public void AddUI(GameObject go, bool isActive = false)
    {
        if (UIBase.Root.transform.Find(go.name) == null)
        {
            GameObject newObject =  Object.Instantiate(go,go.transform.position,go.transform.rotation);
            newObject.transform.SetParent(UIBase.Root.transform,false);
            newObject.name = go.name;
            newObject.SetActive(isActive);
        }
    }
    public GameObject ShowUI(string name)
    {
        if (UIBase.Root.transform.Find(name) is { } found)
        {
            GameObject gameObject;
            (gameObject = found.gameObject).SetActive(true);
            return gameObject;
        }

        return null;
    }
    
    public GameObject ShowUI(GameObject go)
    {
        if (UIBase.Root.transform.Find(go.name) is { } found)
        {
            GameObject gameObject;
            (gameObject = found.gameObject).SetActive(true);
            return gameObject;
        }
        else
        {
            GameObject newObject =  Object.Instantiate(go,go.transform.position,go.transform.rotation);
            newObject.transform.SetParent(UIBase.Root.transform,false);
            newObject.name = go.name;
            newObject.SetActive(true);
            return newObject;
        }
    }

    public T ShowUI<T>(T uiBase) where T : MonoBehaviour
    {
        return ShowUI<T>(uiBase.gameObject);
    }

    public T ShowUI<T>(GameObject go) where T : MonoBehaviour
    {
        GameObject shown = ShowUI(go);
        if (shown != null && shown.TryGetComponent<T>(out T comp))
        {
            return comp;
        }

        return null;
    }
    

    public void HideUI(string name)
    {
        if (UIBase.Root.transform.Find(name) is { } found)
        {
            found.gameObject.SetActive(false);
        }
    }

    public void HideUI<T>(T uiBase) where T : MonoBehaviour
    {
        if (UIBase.Root.transform.Find(uiBase.gameObject.name) is { } found)
        {
            found.gameObject.SetActive(false);
        }
    }
    public void DestroyUI(string name)
    {
        if (UIBase.Root.transform.Find(name) is { } found)
        {
            Object.Destroy(found.gameObject);
        }
    }

    public bool IsInScene(string name)
    {
        if (UIBase.Root.transform.Find(name) is { } found)
        {
            if (found.gameObject.activeInHierarchy)
            {
                return true;
            }
        }
        
        return false;
    }
}