using System;
using System.Collections;
using System.Collections.Generic;
using UI;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class SettingUI_KeyBinding : UIElement
{

    [SerializeField] private TextElement _keyText;
    [SerializeField] private TextElement _actionNameText;
    [SerializeField] private UIElement _keyInputElement;

    private InputAction _input;
    private SettingUI_Controller _controller;

    protected override void Awake()
    {
        base.Awake();

        UI_EventHandler.BindEvent(_keyInputElement.gameObject,Binding,EUIEventType.PointerDown);
    }

    private void Binding(PointerEventData evt)
    {
        PointerEventData.InputButton inputBtn = evt.button;
        
        if (inputBtn != PointerEventData.InputButton.Left || _controller.IsBinding) return;

        _keyText.Text = "입력...";
        _controller.IsBinding = true;

        _input
            .PerformInteractiveRebinding()
            .WithControlsExcluding("Mouse")
            .WithCancelingThrough("<keyboard>/escape")
            .OnComplete(c =>
            {

                _keyText.Text = GetKeyName(c.action.bindings[0].effectivePath);
                _controller.IsBinding = false;
                c.Dispose();

            })
            .OnCancel(c =>
            {

                _keyText.Text = GetKeyName(c.action.bindings[0].effectivePath);
                _controller.IsBinding = false;
                c.Dispose();

            })
            .Start();

    }

    private string GetKeyName(string name)
    {

        return name.Replace("<Keyboard>/", "").ToUpper();

    }

    public void SetInputAction(InputAction action, SettingUI_Controller controller) 
    {
        
        _input = action;
        _keyText.Text = GetKeyName(action.bindings[0].effectivePath);
        _actionNameText.Text = action.name;
        _controller = controller;
    
    }

}
