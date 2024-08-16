/*
* Class: EnemySaveController
* Author: 최대원
* Created: 2024년 6월 07일 금요일
* Description: 적 저장을 위한 컨트롤러
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class EnemyData
{

    public int Id;
    public GameObject Obj;

}

[System.Serializable]
public class EnemySaveData
{

    public List<int> Ids = new();

}

public class EnemySaveController : MonoBehaviour
{

    public List<EnemyData> Datas;

    private EnemySaveData _saveData = new();

    private void Awake()
    {

        // var data = Managers.SaveManager.PlayerSaveData.EnemyData;
        //
        // if (data == null) return;
        // _saveData = data;

        var removes = new List<EnemyData>();

        foreach(var item in Datas)
        {

            if(_saveData.Ids.FindIndex(x => item.Id == x) == -1)
            {

                Destroy(item.Obj);

            }

        }



    }

    private void Start()
    {

        StartCoroutine(SaveCo());

    }

    private IEnumerator SaveCo()
    {

        while (true)
        {

            yield return new WaitForSeconds(1);

            _saveData.Ids.Clear();

            foreach (var item in Datas)
            {

                if (item.Obj != null)
                {

                    _saveData.Ids.Add(item.Id);

                }

            }

        }


    }

    private void OnDestroy()
    {
        
        // if(Managers.SaveManager != null)
        // {
        //
        //     Managers.SaveManager.PlayerSaveData.EnemyData = _saveData;
        //
        // }

    }


}
