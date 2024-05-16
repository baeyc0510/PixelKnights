/*
 * Class: Ability_DebugConsole
 * Author: Yuchan Bae
 * Created: 2024년 5월 16일 목요일
 * Description: 인게임 디버그 콘솔 (개발용)
 */

using Inputs;
using Item;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Utils.Debug;
using Utils;

namespace AbilitySystem.Ability
{
    public class Ability_DebugConsole : AbilityBase
    {
        private string _inputText = String.Empty;
        private bool _showConsole = false;
        private DebugCommands _debugCommands = new DebugCommands();
        private List<string> _subCommands = new List<string>();
        private List<string> _autoCompleteResults = new List<string>(); // 자동완성 결과를 저장할 리스트
        private GUIStyle _textStyle;
        
        public override void Init(AbilitySystemComponent ownerASC, AbilitySpec spec)
        {
            base.Init(ownerASC, spec);
            _textStyle = new GUIStyle();
            _textStyle.fontSize = 20; // 폰트 크기 설정
            _textStyle.normal.textColor = Color.white; // 텍스트 색상 설정
            
            
            _debugCommands.RegisterCommand("Test","TestCommand",TestCommand);
            _debugCommands.RegisterCommand("Spawn.Item","Spawn Item",SpawnItem);
            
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
                
                if (Managers.InputManager.GetKeyDown(EInputAction.Return))
                {
                    ExecuteCommand(_inputText);
                    _inputText = String.Empty;
                    Close();
                }
                
                // 자동완성 명령어 리스트 표시
                string currentInput = _inputText;
                
                if (!string.IsNullOrEmpty(currentInput))
                {
                    _debugCommands.GetStringList(GetParent(currentInput),_subCommands);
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
            
            _debugCommands.ExecuteCommand(command,args);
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
            if (args != null && args.Length > 0)
            {
                Debug.Log("Test Command string " + args[0]);
            }
        }

        private void SpawnItem(string[] args)
        {
            if (args != null && args.Length > 0)
            {
                ItemData itemData = Managers.DataManager.GetItemData(int.Parse(args[0]));
                if (itemData != null)
                {
                    GameplayLibrary.SpawnItem(itemData.CreateItemInstance(), OwnerCharacter.transform.position);
                }
                else
                {
                    Debug.Log("Cannot find item "+args[0]);
                }
            }
        }

        #endregion
    }
}