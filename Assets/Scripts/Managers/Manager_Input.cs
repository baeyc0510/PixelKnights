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
    class Context
    {
        public DefaultInputs Inputs { get; private set; }
        public InputActionMap ActionMap { get; private set; }
        public EInputAction CurrentKey { get; private set; } = EInputAction.None;
        
        public Dictionary<EInputAction, InputAction> Actions = new Dictionary<EInputAction, InputAction>();
        public Dictionary<string, InputAction> NameActionMap = new Dictionary<string, InputAction>();
        public Dictionary<EInputAction, bool> KeyStates = new Dictionary<EInputAction, bool>();
        public Dictionary<EInputAction, Action<InputAction.CallbackContext>> PerformedCallbacks =
            new Dictionary<EInputAction, Action<InputAction.CallbackContext>>();
        public Dictionary<EInputAction, Action<InputAction.CallbackContext>> CanceledCallbacks =
            new Dictionary<EInputAction, Action<InputAction.CallbackContext>>();
        

        public Context(DefaultInputs inputs, string mappingContext)
        {
            Inputs = inputs;
            foreach (EInputAction action in Enum.GetValues(typeof(EInputAction)))
            {
                KeyStates[action] = false;
                Actions[action] = Inputs.FindAction(action.ToString());
            }
        
            ActionMap = Inputs.asset.FindActionMap(mappingContext);
            
            if (ActionMap == null)
            {
                return;
            }
            
            foreach (var action in ActionMap)
            {
                NameActionMap.TryAdd(action.name, action);
                action.performed -= OnActionPerformed;
                action.performed += OnActionPerformed;
                action.canceled -= OnActionCanceled;
                action.canceled += OnActionCanceled;
            }
        }

        public void Enable()
        {
            ActionMap?.Enable();
            foreach (EInputAction action in Enum.GetValues(typeof(EInputAction)))
            {
                KeyStates[action] = false;
            }

            CurrentKey = EInputAction.None;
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
                    if (PerformedCallbacks.ContainsKey(performedKey))
                    {
                        PerformedCallbacks[performedKey].Invoke(context);    
                    }
                }
            }
            else if (action.expectedControlType.Equals("Axis") && action.type == InputActionType.Value)
            {
                if (Enum.TryParse<EInputAction>(action.name, out var actionEnum))
                {
                    performedKey = actionEnum;
                    KeyStates[actionEnum] = true;
                    if (PerformedCallbacks.ContainsKey(performedKey))
                    {
                        PerformedCallbacks[performedKey].Invoke(context);    
                    }
                }
                float value = context.ReadValue<float>();
                string actionName = action.name + (value < 0 ? "Left" : "Right");
                
                if (Enum.TryParse<EInputAction>(actionName, out var actionValueEnum))
                {
                    performedKey = actionValueEnum;
                    if (PerformedCallbacks.ContainsKey(performedKey))
                    {
                        PerformedCallbacks[performedKey].Invoke(context);    
                    }
                }
            }
            else if (action.expectedControlType.Equals("Value") && action.type == InputActionType.Value)
            {
                if (Enum.TryParse<EInputAction>(action.name, out var actionEnum))
                {
                    performedKey = actionEnum;
                    KeyStates[actionEnum] = true;
                    if (PerformedCallbacks.ContainsKey(performedKey))
                    {
                        PerformedCallbacks[performedKey].Invoke(context);    
                    }
                }
                float value = context.ReadValue<float>();
                string actionName = action.name + (value < 0 ? "Left" : "Right");
                
                if (Enum.TryParse<EInputAction>(actionName, out var actionValueEnum))
                {
                    performedKey = actionValueEnum;
                    if (PerformedCallbacks.ContainsKey(performedKey))
                    {
                        PerformedCallbacks[performedKey].Invoke(context);    
                    }
                }
            }

            KeyStates[performedKey] = true;
            CurrentKey = performedKey;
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
                    if (CanceledCallbacks.ContainsKey(canceledKey))
                    {
                        CanceledCallbacks[canceledKey].Invoke(context);    
                    }
                }
            }
            else if (action.expectedControlType.Equals("Axis") && action.type == InputActionType.Value)
            {
                if (Enum.TryParse<EInputAction>(action.name, out var actionEnum))
                {
                    canceledKey = actionEnum;
                    if (CanceledCallbacks.ContainsKey(canceledKey))
                    {
                        CanceledCallbacks[canceledKey].Invoke(context);    
                    }
                }
                
                string leftActionName = action.name + "Left";
                string rightActionName = action.name + "Right";
                
                if (Enum.TryParse<EInputAction>(leftActionName, out var leftActionEnum))
                {
                    if (KeyStates[leftActionEnum] == true)
                    {
                        KeyStates[leftActionEnum] = false;
                        if (CanceledCallbacks.ContainsKey(leftActionEnum))
                        {
                            CanceledCallbacks[leftActionEnum].Invoke(context);    
                        };    
                    }
                }
                if (Enum.TryParse<EInputAction>(rightActionName, out var rightActionEnum))
                {
                    if (KeyStates[rightActionEnum] == true)
                    {
                        KeyStates[rightActionEnum] = false;
                        if (CanceledCallbacks.ContainsKey(rightActionEnum))
                        {
                            CanceledCallbacks[rightActionEnum].Invoke(context);    
                        };  
                    }
                }
            }
            else if (action.expectedControlType.Equals("Value") && action.type == InputActionType.Value)
            {
                if (Enum.TryParse<EInputAction>(action.name, out var actionEnum))
                {
                    canceledKey = actionEnum;
                    CanceledCallbacks[canceledKey]?.Invoke(context);
                }
                
                string leftActionName = action.name + "Left";
                string rightActionName = action.name + "Right";
                
                if (Enum.TryParse<EInputAction>(leftActionName, out var leftActionEnum))
                {
                    if (KeyStates[leftActionEnum] == true)
                    {
                        KeyStates[leftActionEnum] = false;
                        if (CanceledCallbacks.ContainsKey(leftActionEnum))
                        {
                            CanceledCallbacks[leftActionEnum].Invoke(context);    
                        };    
                    }
                }
                if (Enum.TryParse<EInputAction>(rightActionName, out var rightActionEnum))
                {
                    if (KeyStates[rightActionEnum] == true)
                    {
                        KeyStates[rightActionEnum] = false;
                        if (CanceledCallbacks.ContainsKey(rightActionEnum))
                        {
                            CanceledCallbacks[rightActionEnum].Invoke(context);    
                        };  
                    }
                }
            }

            KeyStates[canceledKey] = false;
            if (CurrentKey == canceledKey)
            {
                CurrentKey = EInputAction.None;
            }
        }
    }

    private DefaultInputs _inputs;
    private Dictionary<string,Context> _contexts = new Dictionary<string,Context>();
    private Context _currentContext;
    /// <summary>
    /// ActionMap을 활성화
    /// </summary>
    /// <param name="mappingContext">활성화를 원하는 Mapping Context</param>
    public void Enable(string mappingContext)
    {
        if (_inputs == null)
        {
            _inputs = new DefaultInputs();
        }
        foreach (var contextToDisable in _contexts.Values)
        {
            contextToDisable.ActionMap?.Disable();
        }
        
        if (_contexts.TryGetValue(mappingContext, out Context context))
        {
            if (mappingContext == "Gameplay")
            {
                LoadOverride();
            }
        }
        else
        {
            _contexts.Add(mappingContext,new Context(_inputs, mappingContext));
            
        }
        
        _contexts[mappingContext].Enable();
        _currentContext = _contexts[mappingContext];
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
        _contexts["Gameplay"].Inputs.LoadBindingOverridesFromJson(Managers.SaveManager.Config.InputBindings);
    }

    /// <summary>
    /// 현재 프레임에서 키가 눌려있는지 반환
    /// </summary>
    /// <param name="inputAction">확인을 원하는 InputAction Type</param>
    /// <returns>현재 프레임에서 키가 눌린 경우 true</returns>
    public bool GetKeyDown(EInputAction inputAction)
    {
        if (_currentContext.Actions.TryGetValue(inputAction, out var action) && action != null)
        {
            return action.WasPerformedThisFrame();
        }
        return false;
    }
    
    public bool GetKeyDown(string actionName)
    {
        if (_currentContext != null)
        {
            if (_currentContext.NameActionMap.TryGetValue(actionName, out InputAction action))
            {
                return action.WasPerformedThisFrame();
            }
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
        return _currentContext.KeyStates[inputAction];
    }

    /// <summary>
    /// 가장 최근에 눌려있는 키를 반환
    /// </summary>
    /// <returns>가장 최근에 눌려있는 키</returns>
    public EInputAction GetCurrentKeyPressed()
    {
        return _currentContext.CurrentKey;
    }

    /// <summary>
    /// InputAction 활성 이벤트에 콜백 함수 바인딩
    /// </summary>
    /// <param name="mappingContext">Context Name</param>
    /// <param name="inputAction">Target input action</param>
    /// <param name="callback">Invoked when input action performed</param>
    public void BindActionPerformed(string mappingContext, EInputAction inputAction, Action<InputAction.CallbackContext> callback)
    {
        if (_contexts.TryGetValue(mappingContext,out var context))
        {
            if (!context.PerformedCallbacks.ContainsKey(inputAction))
            {
                context.PerformedCallbacks.Add(inputAction,callback);
            }
            else
            {
                context.PerformedCallbacks[inputAction] += callback;
            }
        }
        
    }

    /// <summary>
    /// InputAction 종료 이벤트에 콜백 함수 바인딩
    /// </summary>
    /// <param name="mappingContext">Context Name</param>
    /// <param name="inputAction">Target input action</param>
    /// <param name="callback">Invoked when input action canceled</param>
    public void BindActionCanceled(string mappingContext,EInputAction inputAction, Action<InputAction.CallbackContext> callback)
    {
        if (_contexts.TryGetValue(mappingContext,out var context))
        {
            if (!context.CanceledCallbacks.ContainsKey(inputAction))
            {
                context.CanceledCallbacks.Add(inputAction,callback);
            }
            else
            {
                context.CanceledCallbacks[inputAction] += callback;
            }
        }
    }

    /// <summary>
    /// InputAction 활성 이벤트에 바인딩 된 콜백 제거
    /// </summary>
    public void ReleaseActionPerformed(string mappingContext,EInputAction inputAction, Action<InputAction.CallbackContext> callback)
    {
        if (_contexts.TryGetValue(mappingContext, out var context))
        {
            if (context.PerformedCallbacks.ContainsKey(inputAction))
            {
                context.PerformedCallbacks[inputAction] -= callback;

                if (context.PerformedCallbacks[inputAction] == null)
                {
                    context.PerformedCallbacks.Remove(inputAction);
                }
            }
        }
    }
    /// <summary>
    /// InputAction 종료 이벤트에 바인딩 된 콜백 제거
    /// </summary>
    public void ReleaseActionCanceled(string mappingContext,EInputAction inputAction, Action<InputAction.CallbackContext> callback)
    {
        if (_contexts.TryGetValue(mappingContext, out var context))
        {
            if (context.CanceledCallbacks.ContainsKey(inputAction))
            {
                context.CanceledCallbacks[inputAction] -= callback;

                if (context.CanceledCallbacks[inputAction] == null)
                {
                    context.CanceledCallbacks.Remove(inputAction);
                }
            }
        }
    }



    public DefaultInputs GetInputs()
    {
        if (_inputs == null)
        {
            _inputs = new DefaultInputs();
        }
        return _inputs;
    }
    
    /// <summary>
    /// Get current input asset
    /// </summary>
    /// <returns>Input asset (DefaultInputs)</returns>
    public InputActionAsset GetInputAsset()
    {
        return _inputs.asset;
    }

    public string GetFirstBoundKey(string actionName)
    {
        if (_currentContext != null && _currentContext.NameActionMap.TryGetValue(actionName, out InputAction action))
        {
            if (action.bindings.Count > 0)
            {
                // 첫 번째 바인딩의 경로를 사람이 읽을 수 있는 문자열로 변환하여 반환
                return InputControlPath.ToHumanReadableString(action.bindings[0].effectivePath, InputControlPath.HumanReadableStringOptions.OmitDevice);
            }
        }
    
        return "No Key Bound";
    }
    
    public void Clear()
    {
        _contexts.Clear();
    }
}
