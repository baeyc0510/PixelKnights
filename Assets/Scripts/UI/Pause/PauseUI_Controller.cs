using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseUI_Controller : UIElement
{

    [SerializeField] private QuestUI_QuestPanel _questPanel;
    [SerializeField] private UIElement _panelRoot;
    [SerializeField] private UIElement _panel;

    private bool _isPause;

    protected override void Awake()
    {
        
        base.Awake();

        Managers.InputManager.BindActionPerformed(Inputs.EInputAction.Pause, HandlePauseKeyPress);

    }

    private void HandlePauseKeyPress(InputAction.CallbackContext context)
    {

        Pause();

    }

    public void Pause()
    {

        if (_isPause) return;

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

        _isPause = false;
        _panel.gameObject.SetActive(false);

        Time.timeScale = 1;

    }

    private void OnDestroy()
    {

        Time.timeScale = 1;

    }

}
