/*
* Class: TalkSystem
* Author: 최대원
* Created: 2024년 4월 19일 금요일
* Description: 대화 관리 시스템
*/

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TalkSystem : MonoBehaviour
{

    [SerializeField] private TalkUI_Controller _talkUIPrefab;
    [SerializeField] private Transform _rootCanvas;


    private TalkUI_Controller _talkUI;

    public static TalkSystem Instance { get; private set; }

    private void Awake()
    {
        
        Instance = this;

        _talkUI = Instantiate(_talkUIPrefab, _rootCanvas);

    }

    public void StartTalking(Action endCallback, TalkDataSO talk)
    {

        StartCoroutine(StartTalking(talk, endCallback));

    }

    /// <summary>
    /// 대화를 시작
    /// </summary>
    /// <param name="talk"></param>
    /// <returns></returns>
    public IEnumerator StartTalking(TalkDataSO talk, Action endCallback = null)
    {

        _talkUI.gameObject.SetActive(true);

        foreach (var item in talk.TalkDatas)
        {

            yield return StartCoroutine(_talkUI.SetUpUI(item.TalkName, item.TalkText, item.TalkSprite));

            yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.F)); //나중에 InputSystem기반으로 바꾸기

        }

        endCallback?.Invoke();
        _talkUI.gameObject.SetActive(false);

    }

}
