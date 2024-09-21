/*
* Class: TitleUI_Controller
* Author: 최대원
* Created: 2024년 4월 25일 목요일
* Description: 타이틀UI를 컨트롤 하는 스크립트
*/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;

public class TitleUI_Controller : UIElement
{

    private PopUpUI_Controller _popUp;

    protected override void Awake()
    {

        base.Awake();

        _popUp = FindObjectOfType<PopUpUI_Controller>();

    }

    /// <summary>
    /// 씬을 바꾼다
    /// </summary>
    /// <param name="sceneName"></param>
    public void LoadScene(string sceneName)
    {
        Managers.PreLoad((() =>
        {
            Addressables.LoadSceneAsync(sceneName);
        }), (s => Debug.Log(s)));
    }

    public void ExitGame()
    {

        _popUp.PopUp("종료하시겠습니까?", Accept, null);

        void Accept()
        {

            Application.Quit();

        }


    }

}
