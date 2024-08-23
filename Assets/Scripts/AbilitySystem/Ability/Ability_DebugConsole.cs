/*
 * Class: Ability_DebugConsole
 * Author: Yuchan Bae
 * Created: 2024년 5월 16일 목요일
 * Description: 인게임 디버그 콘솔 (개발용)
 */

using Inputs;
using Interaction;
using InventorySystem;
using Item;
using Props;
using Stages;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using Utils;
using Utils.DebugTools;

namespace AbilitySystem.Ability
{
    public class Ability_DebugConsole : AbilityBase
    {
        private string _inputText = String.Empty;
        private bool _showConsole = false;
        private DebugCommands _debugCommands = new DebugCommands();
        private List<string> _subCommands = new List<string>();
        private List<string> _autoCompleteResults = new List<string>(); // 자동완성 결과를 저장할 리스트
        private string _prevCommand = String.Empty;
        private GUIStyle _textStyle;
        
        public override void Init(AbilitySystemComponent ownerASC, AbilitySpec spec)
        {
            base.Init(ownerASC, spec);
            _textStyle = new GUIStyle();
            _textStyle.fontSize = 20; // 폰트 크기 설정
            _textStyle.normal.textColor = Color.white; // 텍스트 색상 설정
            
            
            _debugCommands.RegisterCommand("Test","TestCommand",TestCommand);
            _debugCommands.RegisterCommand("Spawn.Item","Spawn Item",SpawnItem);
            _debugCommands.RegisterCommand("AbilitySystem.SetAttributeValue","Set Attribute Value",SetAttributeValue,
                "Health","MaxHealth","AttackPower","Armor");
            //_debugCommands.RegisterCommand("Inventory.GiveItem","Give Item",GiveItem);
            // _debugCommands.RegisterCommand("Inventory.GiveGold","Give Gold",GiveGold);
            _debugCommands.RegisterCommand("Move.WarpToStage","Warp To Target Stage",WarpToStage);
            
        }

        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
            
            Managers.InputManager.Enable("Debug");
            _inputText = String.Empty;

            this.WaitSeconds(0.01f, (() =>
            {
                _showConsole = !_showConsole;
                EndAbility();
            }));
        }

        private void OnGUI()
        {
            if (_showConsole)
            {
                // GUI 창 생성
                float y = 0f;
                GUI.Box(new Rect(0, y, Screen.width, 30), "");
                GUI.backgroundColor = new Color(0, 0, 0, 0.5f); // 배경색 반투명

                GUI.SetNextControlName("ConsoleInput");
                // 텍스트 필드와 버튼 추가
                _inputText = GUI.TextField(new Rect(10, y + 5, Screen.width - 100, 30), _inputText,_textStyle);
                GUI.FocusControl("ConsoleInput");
                
                if (Managers.InputManager.GetKeyDown("Return"))
                {
                    ExecuteCommand(_inputText);
                    _inputText = String.Empty;
                    Close();
                }
                else if (Managers.InputManager.GetKeyDown("Tab"))
                {
                    if (_autoCompleteResults.Count > 0 && !string.IsNullOrEmpty(_autoCompleteResults[0]))
                    {
                        _inputText = _autoCompleteResults[0];
                        TextEditor te = (TextEditor)GUIUtility.GetStateObject(typeof(TextEditor), GUIUtility.keyboardControl);
                        if (te != null)
                        {
                            te.MoveTextEnd();
                        }
                        _autoCompleteResults.Clear();
                    }
                }
                else if (Managers.InputManager.GetKeyDown("Up"))
                {
                    if (!string.IsNullOrEmpty(_prevCommand))
                    {
                        _inputText = _prevCommand;
                        TextEditor te = (TextEditor)GUIUtility.GetStateObject(typeof(TextEditor), GUIUtility.keyboardControl);
                        if (te != null)
                        {
                            te.MoveTextEnd();
                        }
                    }
                }
                
                
                // 자동완성 명령어 리스트 표시
                string currentInput = _inputText;
                
                if (!string.IsNullOrEmpty(currentInput))
                {
                    string command = ExtractCommand(currentInput);
                    
                    if (currentInput[^1] == ' ' &&  _debugCommands.DoesCompleteCommand(command))
                    {
                        _debugCommands.GetHelpStringList(command, _subCommands);
                    }
                    else if(!currentInput.Contains(' '))
                    {
                        _debugCommands.GetStringList(GetParent(currentInput),_subCommands);
                    }
                    
                    _autoCompleteResults =  _subCommands.Where(c => c.ToLower().StartsWith(currentInput.ToLower())).ToList();
                    string autoCompleteText = string.Join("\n", _autoCompleteResults);
                    _textStyle.normal.textColor = Color.yellow;
                    GUI.Label(new Rect(10, y + 35, Screen.width - 20, 30*autoCompleteText.Length), autoCompleteText,_textStyle);
                    _textStyle.normal.textColor = Color.white;
                }
                
                
            }
        }

        private void ExecuteCommand(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return;
            }
            string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries); // 연속된 공백 무시

            string command = words[0];
            string[] args = new string[words.Length - 1];
            if (words.Length > 1)
            {
                Array.Copy(words, 1, args, 0, words.Length - 1);
            }

            if (_debugCommands.ExecuteCommand(command, args))
            {
                _prevCommand = command;
            }
        }

        private string GetParent(string input)
        {
            int dotIdx = input.LastIndexOf('.');

            if (dotIdx != -1)
            {
                return input.Substring(0, dotIdx);
            }

            return String.Empty;
        }

        private string ExtractCommand(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }
            string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries); // 연속된 공백 무시

            return words[0];
        }
        private void Close()
        {
            GUI.FocusControl(null); // 포커스 해제
            _showConsole = false;
            Managers.InputManager.Enable("Gameplay");
        }

        protected override void OnEndAbility()
        {
            base.OnEndAbility();
            
        }

        #region Commands

        private void TestCommand(string[] args)
        {
            if (args != null)
            {
                Debug.Log("Test Command string " + args[0]);
            }
        }

        private void SpawnItem(string[] args)
        {
            if (args != null)
            {
                ItemData itemData = Managers.DataManager.GetItemData(int.Parse(args[0]));
                if (itemData != null)
                {
                    StageBase currentStage = Managers.Gameplay.GetCurrentStage(); 
                    GameplayLibrary.SpawnItem(currentStage,itemData.CreateItemInstance(), OwnerCharacter.transform.position);
                }
                else
                {
                    Debug.Log("Cannot find item "+args[0]);
                }
            }
        }

        private void SetAttributeValue(string[] args)
        {
            if (args != null && args.Length > 1)
            {
                if (Enum.TryParse(args[0], out EAttributeDef attributeDef))
                {
                    OwnerCharacter.GetAttributeSet().GetAttribute(attributeDef).BaseValue = float.Parse(args[1]);
                    OwnerCharacter.GetAttributeSet().GetAttribute(attributeDef).Value = float.Parse(args[1]);
                }
            }
        }

        private void GiveGold(string[] args)
        {
            if (args != null)
            {
                if (OwnerCharacter is IInventoryInterface inventoryInterface)
                {
                    inventoryInterface.GetInventory().Gold += int.Parse(args[0]);
                }
            }
        }

        private void GiveItem(string[] args)
        {
            if (args != null)
            {
                ItemData data = Managers.DataManager.GetItemData(int.Parse(args[0]));
                if (data == null)
                {
                    return;
                }

                ItemInstance instance = data.CreateItemInstance();

                if (args.Length >= 2)
                {
                    instance.StackCount = int.Parse(args[1]);
                }

                if (OwnerCharacter is IInventoryInterface inventoryInterface)
                {
                    inventoryInterface.GetInventory().TryAddItem(instance);
                }
            }
        }

        private void WarpToStage(string[] args)
        {
            if (args != null)
            {
                int stageId = int.Parse(args[0]);

                foreach (var stage in Managers.Gameplay.GetStages())
                {
                    if (stage.StageId == stageId)
                    {
                        stage.gameObject.SetActive(true);
                        var bounds = stage.CameraConfinerShape.bounds;

                        Portal portal = stage.GetComponentInChildren<Portal>();
                        if (portal != null)
                        {
                            OwnerCharacter.transform.position =
                                portal.transform.position + new Vector3(0.1f, 1.0f, 0.0f);
                        }
                        else
                        {
                            OwnerCharacter.transform.position = new Vector3(bounds.min.x + 5,
                                bounds.min.y + 5, 0);
                        }
                        Managers.Gameplay.ChangeStage(stage);
                        break;
                    }
                }
                
            }
            
        }
        
        #endregion
    }
}