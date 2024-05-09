/*
 * Class: Manager_Input
 * Author: Yuchan Bae
 * Created: 2024년 4월 19일 금요일
 * Description: Input 이벤트 및 키 입력 정보를 관리하는 매니저 클래스 
 */

using Inputs;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Manager_Input
{
    private DefaultInputs _inputs;
    private InputActionMap _actionMap = null;
    private Dictionary<EInputAction, InputAction> _actions = new Dictionary<EInputAction, InputAction>();
    private Dictionary<EInputAction, bool> _keyStates = new Dictionary<EInputAction, bool>();
    private Dictionary<EInputAction, Action<InputAction.CallbackContext>> _performedCallbacks =
        new Dictionary<EInputAction, Action<InputAction.CallbackContext>>();
    private Dictionary<EInputAction, Action<InputAction.CallbackContext>> _canceledCallbacks =
        new Dictionary<EInputAction, Action<InputAction.CallbackContext>>();
    private EInputAction _currentKey = EInputAction.None;
    
    /// <summary>
    /// ActionMap을 활성화
    /// </summary>
    /// <param name="mappingContext">활성화를 원하는 Mapping Context</param>
    public void Enable(string mappingContext)
    {
        _inputs = new DefaultInputs();
        LoadOverride();

        _keyStates.Clear();
        _performedCallbacks.Clear();
        _canceledCallbacks.Clear();
        
        foreach (EInputAction action in Enum.GetValues(typeof(EInputAction)))
        {
            _keyStates[action] = false;
            _actions[action] = _inputs.FindAction(action.ToString());
        }
        
        _actionMap = _inputs.asset.FindActionMap(mappingContext);
        if (_actionMap == null)
        {
            return;
        }
        
        _actionMap.Enable();
        foreach (var action in _actionMap)
        {
            action.performed += OnActionPerformed;
            action.canceled += OnActionCanceled;
        }
    }

    // 입력 발생시
    private void OnActionPerformed(InputAction.CallbackContext context)
    {
        InputAction action = context.action;
        EInputAction performedKey = EInputAction.None;
        
        if (action.expectedControlType.Equals("Button"))
        {
            if (Enum.TryParse<EInputAction>(action.name, out var actionEnum))
            {
                performedKey = actionEnum;
                if (_performedCallbacks.ContainsKey(performedKey))
                {
                    _performedCallbacks[performedKey].Invoke(context);    
                }
            }
        }
        else if (action.expectedControlType.Equals("Axis") && action.type == InputActionType.Value)
        {
            if (Enum.TryParse<EInputAction>(action.name, out var actionEnum))
            {
                performedKey = actionEnum;
                _keyStates[actionEnum] = true;
                if (_performedCallbacks.ContainsKey(performedKey))
                {
                    _performedCallbacks[performedKey].Invoke(context);    
                }
            }
            float value = context.ReadValue<float>();
            string actionName = action.name + (value < 0 ? "Left" : "Right");
            
            if (Enum.TryParse<EInputAction>(actionName, out var actionValueEnum))
            {
                performedKey = actionValueEnum;
                if (_performedCallbacks.ContainsKey(performedKey))
                {
                    _performedCallbacks[performedKey].Invoke(context);    
                }
            }
        }
        else if (action.expectedControlType.Equals("Value") && action.type == InputActionType.Value)
        {
            if (Enum.TryParse<EInputAction>(action.name, out var actionEnum))
            {
                performedKey = actionEnum;
                _keyStates[actionEnum] = true;
                if (_performedCallbacks.ContainsKey(performedKey))
                {
                    _performedCallbacks[performedKey].Invoke(context);    
                }
            }
            float value = context.ReadValue<float>();
            string actionName = action.name + (value < 0 ? "Left" : "Right");
            
            if (Enum.TryParse<EInputAction>(actionName, out var actionValueEnum))
            {
                performedKey = actionValueEnum;
                if (_performedCallbacks.ContainsKey(performedKey))
                {
                    _performedCallbacks[performedKey].Invoke(context);    
                }
            }
        }

        _keyStates[performedKey] = true;
        _currentKey = performedKey;
    }
    
    // 입력 종료시
    private void OnActionCanceled(InputAction.CallbackContext context)
    {
        InputAction action = context.action;
        EInputAction canceledKey = EInputAction.None;
        
        if (action.expectedControlType.Equals("Button"))
        {
            if (Enum.TryParse<EInputAction>(action.name, out var actionEnum))
            {
                canceledKey = actionEnum;
                if (_canceledCallbacks.ContainsKey(canceledKey))
                {
                    _canceledCallbacks[canceledKey].Invoke(context);    
                }
            }
        }
        else if (action.expectedControlType.Equals("Axis") && action.type == InputActionType.Value)
        {
            if (Enum.TryParse<EInputAction>(action.name, out var actionEnum))
            {
                canceledKey = actionEnum;
                if (_canceledCallbacks.ContainsKey(canceledKey))
                {
                    _canceledCallbacks[canceledKey].Invoke(context);    
                }
            }
            
            string leftActionName = action.name + "Left";
            string rightActionName = action.name + "Right";
            
            if (Enum.TryParse<EInputAction>(leftActionName, out var leftActionEnum))
            {
                if (_keyStates[leftActionEnum] == true)
                {
                    _keyStates[leftActionEnum] = false;
                    if (_canceledCallbacks.ContainsKey(leftActionEnum))
                    {
                        _canceledCallbacks[leftActionEnum].Invoke(context);    
                    };    
                }
            }
            if (Enum.TryParse<EInputAction>(rightActionName, out var rightActionEnum))
            {
                if (_keyStates[rightActionEnum] == true)
                {
                    _keyStates[rightActionEnum] = false;
                    if (_canceledCallbacks.ContainsKey(rightActionEnum))
                    {
                        _canceledCallbacks[rightActionEnum].Invoke(context);    
                    };  
                }
            }
        }
        else if (action.expectedControlType.Equals("Value") && action.type == InputActionType.Value)
        {
            if (Enum.TryParse<EInputAction>(action.name, out var actionEnum))
            {
                canceledKey = actionEnum;
                _canceledCallbacks[canceledKey]?.Invoke(context);
            }
            
            string leftActionName = action.name + "Left";
            string rightActionName = action.name + "Right";
            
            if (Enum.TryParse<EInputAction>(leftActionName, out var leftActionEnum))
            {
                if (_keyStates[leftActionEnum] == true)
                {
                    _keyStates[leftActionEnum] = false;
                    if (_canceledCallbacks.ContainsKey(leftActionEnum))
                    {
                        _canceledCallbacks[leftActionEnum].Invoke(context);    
                    };    
                }
            }
            if (Enum.TryParse<EInputAction>(rightActionName, out var rightActionEnum))
            {
                if (_keyStates[rightActionEnum] == true)
                {
                    _keyStates[rightActionEnum] = false;
                    if (_canceledCallbacks.ContainsKey(rightActionEnum))
                    {
                        _canceledCallbacks[rightActionEnum].Invoke(context);    
                    };  
                }
            }
        }

        _keyStates[canceledKey] = false;
        if (_currentKey == canceledKey)
        {
            _currentKey = EInputAction.None;
        }
    }

    /// <summary>
    /// InputAction을 활성화
    /// </summary>
    public void Enable()
    {

        LoadOverride();
        _inputs.Enable();

    }

    /// <summary>
    /// InputAction을 비활성화
    /// </summary>
    public void Disable()
    {

        _inputs.Disable();

    }

    /// <summary>
    /// 키 재설정 데이터를 불러오기
    /// </summary>
    private void LoadOverride()
    {

        _inputs.LoadBindingOverridesFromJson(Managers.SaveManager.LoadInputData());

    }

    /// <summary>
    /// 현재 프레임에서 키가 눌려있는지 반환
    /// </summary>
    /// <param name="inputAction">확인을 원하는 InputAction Type</param>
    /// <returns>현재 프레임에서 키가 눌린 경우 true</returns>
    public bool GetKeyDown(EInputAction inputAction)
    {
        if (_actions.TryGetValue(inputAction, out var action) && action != null)
        {
            return action.WasPerformedThisFrame();
        }
        return false;
    }
    
    /// <summary>
    /// 키가 눌려있는 상태인지 확인하여 반환
    /// </summary>
    /// <param name="inputAction">확인을 원하는 InputAction Type</param>
    /// <returns>키가 눌려있는 상태이면 true</returns>
    public bool GetKeyPressed(EInputAction inputAction)
    {
        return _keyStates[inputAction];
    }

    /// <summary>
    /// 가장 최근에 눌려있는 키를 반환
    /// </summary>
    /// <returns>가장 최근에 눌려있는 키</returns>
    public EInputAction GetCurrentKeyPressed()
    {
        return _currentKey;
    }
    
    /// <summary>
    /// InputAction 활성 이벤트에 콜백 함수 바인딩
    /// </summary>
    /// <param name="inputAction">Target input action</param>
    /// <param name="callback">Invoked when input action performed</param>
    public void BindActionPerformed(EInputAction inputAction, Action<InputAction.CallbackContext> callback)
    {
        if (!_performedCallbacks.ContainsKey(inputAction))
        {
            _performedCallbacks.Add(inputAction,callback);
            Debug.Log($"bind {inputAction.ToString()}");
        }
        else
        {
            _performedCallbacks[inputAction] += callback;
        }
    }
    /// <summary>
    /// InputAction 종료 이벤트에 콜백 함수 바인딩
    /// </summary>
    /// <param name="inputAction">Target input action</param>
    /// <param name="callback">Invoked when input action canceled</param>
    public void BindActionCanceled(EInputAction inputAction, Action<InputAction.CallbackContext> callback)
    {
        if (!_canceledCallbacks.ContainsKey(inputAction))
        {
            _canceledCallbacks.Add(inputAction,callback);
        }
        else
        {
            _canceledCallbacks[inputAction] += callback;
        }
    }

    /// <summary>
    /// InputAction 활성 이벤트에 바인딩 된 콜백 제거
    /// </summary>
    public void ReleaseActionPerformed(EInputAction inputAction, Action<InputAction.CallbackContext> callback)
    {
        if (_performedCallbacks.ContainsKey(inputAction))
        {
            _performedCallbacks[inputAction] -= callback;

            if (_performedCallbacks[inputAction] == null)
            {
                _performedCallbacks.Remove(inputAction);
            }
        }
    }
    /// <summary>
    /// InputAction 종료 이벤트에 바인딩 된 콜백 제거
    /// </summary>
    public void ReleaseActionCanceled(EInputAction inputAction, Action<InputAction.CallbackContext> callback)
    {
        if (_canceledCallbacks.ContainsKey(inputAction))
        {
            _canceledCallbacks[inputAction] -= callback;

            if (_canceledCallbacks[inputAction] == null)
            {
                _canceledCallbacks.Remove(inputAction);
            }
        }
    }
    
    /// <summary>
    /// Get current input asset
    /// </summary>
    /// <returns>Input asset (DefaultInputs)</returns>
    public DefaultInputs GetInputAsset()
    {
        return _inputs;
    }

    public void Clear()
    {
        _inputs?.Disable();
        _actionMap?.Disable();
        _inputs = null;
        _actionMap = null;
        _keyStates.Clear();
        _performedCallbacks.Clear();
        _canceledCallbacks.Clear();
        _currentKey = EInputAction.None;
    }
}
