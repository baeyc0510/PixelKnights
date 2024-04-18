/*
 * Class: Manager_Asset
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: (Write DESCRIPTION)
 */

using System;
using System.Collections;
using System.Collections.Generic;
using Item;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Object = UnityEngine.Object;

public class Manager_Asset
{ 
    public Dictionary<string, UnityEngine.Object> _loadedAssets = new Dictionary<string, UnityEngine.Object>();
    private Dictionary<string, AsyncOperationHandle> _handles = new Dictionary<string, AsyncOperationHandle>();
    
    public T GetLoadedAsset<T>(string key) where T : Object
    {
        if (_loadedAssets.TryGetValue(key, out Object resource))
            return resource as T;
        
        return null;
    }
    
    private void LoadAsync<T>(string key, Action<T> callback = null) where T : UnityEngine.Object
    {
        if (_loadedAssets.TryGetValue(key, out Object resource))
        {
            callback?.Invoke(resource as T);
            return;
        }

        string loadKey = key;

        var asyncOperation = Addressables.LoadAssetAsync<T>(loadKey);
        asyncOperation.Completed += (handle) =>
        {
            _loadedAssets.TryAdd(key, handle.Result);
            _handles.TryAdd(key, asyncOperation);
            callback?.Invoke(handle.Result);
        };
    }

    public void LoadSynchronous<T>(string key) where T : UnityEngine.Object
    {
        AsyncOperationHandle<T> handle = Addressables.LoadAssetAsync<T>(key);

        T result = handle.WaitForCompletion() as T;

        if (result != null)
        {
            _loadedAssets.TryAdd(key, result);
            _handles.TryAdd(key, handle);
        }
    }
    public void LoadAllAsync<T>(string label, Action<string, int, int> callback) where T : UnityEngine.Object
    {
        var asyncOperation = Addressables.LoadResourceLocationsAsync(label, typeof(T));
        asyncOperation.Completed += (handle) =>
        {
            int loadCount = 0;
            int totalCount = handle.Result.Count;

            foreach (var result in handle.Result)
            {
                LoadAsync<T>(result.PrimaryKey, (obj) =>
                {
                    loadCount++;
                    callback?.Invoke(result.PrimaryKey, loadCount, totalCount);
                });
            }
        };
    }
    public void Clear()
    {
        _loadedAssets.Clear();

        foreach (var handle in _handles)
            Addressables.Release(handle);

        _handles.Clear();
    }

    public ItemData GetItemData(int itemId)
    {
        return null;
    }
}
