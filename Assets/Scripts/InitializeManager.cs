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

        Managers.AssetManager.LoadAllAsync<Object>("PreLoad", (key, count, totalCount) =>
        {
            if (count == totalCount)
            {

                Managers.SaveManager.LoadConfig();
                Managers.SoundManager.Init();
                Managers.DataManager.LoadAllData((_, _, _) =>
                {

                    //Managers.QuestManager.Load();

                });

            }

        });



    }

}
