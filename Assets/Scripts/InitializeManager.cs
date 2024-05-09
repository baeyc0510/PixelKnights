/*
* Class: InitializeManager
* Author: 최대원
* Created: 2024년 5월 09일 목요일
* Description: 초기화
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InitializeManager : MonoBehaviour
{

    private void Awake()
    {

        if(Managers.Initialized == false)
        {

            Managers.AssetManager.LoadAllAsync<Object>("PreLoad", (key, count, totalCount) =>
            {

                if (count == totalCount)
                {

                    Managers.QuestManager.Load();
                    Managers.SaveManager.LoadData();
                    Managers.SoundManager.Init();
                    Managers.ItemManager.Init();

                }

            });


        }


    }

}
