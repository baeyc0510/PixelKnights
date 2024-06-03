/*
 * Class: PauseUI_Controller
 * Author: 최대원
 * Created: 2024년 5월 07일 화요일
 * Description: 일시정지 UI
 */

using Sound;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseUI_Controller : UIElement
{

    [SerializeField] private QuestUI_QuestPanel _questPanel;
    [SerializeField] private UIElement _panelRoot;
    [SerializeField] private UIElement _panel;
    [SerializeField] private AudioClip _pauseSound;

    private bool _isPause;

    protected override void Awake()
    {
        
        base.Awake();

    }

    private void Update()
    {
        
        if(Managers.InputManager.GetKeyDown(Inputs.EInputAction.Pause))
        {

            Managers.SoundManager.PlaySound(_pauseSound, ESoundType.SFX);
            Pause();

        }

    }

    public void Pause()
    {

        if (_isPause) return;

        Managers.InputManager.Disable();

        _isPause = true;
        _panel.gameObject.SetActive(true);

        Time.timeScale = 0;

        _panelRoot.Clear();

        var quests = Managers.QuestManager.GetReceiveQuest();

        foreach(var item in quests)
        {

            var panel = _panelRoot.CloneElement(_questPanel);
            panel.SetUpData(item, null);

        }

    }

    public void Resum()
    {

        if (!_isPause) return;

        Managers.InputManager.Enable();

        _isPause = false;
        _panel.gameObject.SetActive(false);

        Time.timeScale = 1;

    }

    public void Exit()
    {

        SceneManager.LoadScene("IntroScene");

    }

    private void OnDestroy()
    {

        Time.timeScale = 1;

    }

}
