using System.Collections.Generic;
using UnityEngine;
public class Manager_UI
{
    private Dictionary<string, GameObject> _uiMap = new Dictionary<string, GameObject>();

    public GameObject ShowUI(GameObject go)
    {
        GameObject newObject =  Object.Instantiate(go);
        
        if (newObject != null)
        {
            _uiMap.Add(go.name,newObject);
        }
        
        return newObject;
    }

    public void CloseUI(string name)
    {
        if (_uiMap.TryGetValue(name, out GameObject go) && go != null)
        {
            Object.Destroy(go);
            _uiMap.Remove(name);
        }
    }

    public bool IsInScene(string name)
    {
        if (_uiMap.TryGetValue(name, out GameObject go) && go != null)
        {
            return true;
        }

        return false;
    }
}