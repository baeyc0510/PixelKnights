/*
 * Class: DebugCommands
 * Author: Yuchan Bae
 * Created: 2024년 5월 16일 목요일
 * Description: (Write DESCRIPTION)
 */

using System;
using System.Collections.Generic;
using System.Linq;

namespace Utils.DebugTools
{
    public class DebugCommand
    {
        public string Command { get; private set; }
        public string Parent { get; private set; }
        public string Description { get; private set; }

        public List<string> HelpParams = new List<string>();
        
        private Action<string[]> _callback;
        
        public DebugCommand(string commandString, string description, Action<string[]> action)
        {
            Command = commandString;
            int lastDotIndex = commandString.LastIndexOf('.');
            if (lastDotIndex != -1)
            {
                Parent = commandString.Substring(0, lastDotIndex);
            }
            else
            {
                Parent = "root";
            }
            
            Description = description;
            _callback += action;
        }

        public void Execute(string[] args)
        {
            _callback?.Invoke(args);
        }

        public void AddHelpParam(string param)
        {
            HelpParams.Add(param);
        }

        public void AddHelpParams(params string[] helpParams)
        {
            foreach (var param in helpParams)
            {
                HelpParams.Add(param);
            }
        }
    }
    public class DebugCommands
    {
        private Dictionary<string, List<DebugCommand>> _commands = new Dictionary<string, List<DebugCommand>>();
        private HashSet<string> _rootSet = new HashSet<string>();
        private List<string> _rootList = new List<string>();
        
        public DebugCommand RegisterCommand(string commandString, string description, Action<string[]> action, params string[] helpParams)
        {
            DebugCommand cmd = new DebugCommand(commandString, description, action);

            if (_commands.ContainsKey(cmd.Parent))
            {
                _commands[cmd.Parent.ToLower()].Add(cmd);
            }
            else
            {
                List<DebugCommand> list = new List<DebugCommand> { cmd };
                _commands.Add(cmd.Parent.ToLower(),list);
            }
            
            if (cmd.Parent == "root")
            {
                List<DebugCommand> list = new List<DebugCommand> { cmd };
                _commands.TryAdd(cmd.Command.ToLower(), list);
                string root = cmd.Command.Split('.')[0];
                if (_rootSet.Add(root))
                {
                    _rootList.Add(root);
                }
            }
            else
            {
                string root = cmd.Parent.Split('.')[0];
                if (_rootSet.Add(root))
                {
                    _rootList.Add(root);
                }
            }

            if (helpParams != null)
            {
                cmd.AddHelpParams(helpParams);
            }

            return cmd;
        }

        public List<DebugCommand> GetList(string parent)
        {
            if (_commands.TryGetValue(parent, out List<DebugCommand> list))
            {
                return list;
            }

            return null;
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

        public void GetStringList(string parent,List<string> container)
        { 
            container.Clear();
            if (_commands.TryGetValue(parent.ToLower(), out List<DebugCommand> list))
            {
                foreach (var cmd in list)
                {
                    container.Add(cmd.Command);
                }
            }
            else
            {
                foreach (var root in _rootList)
                {
                    container.Add(root);
                }
            }
        }

        public void GetHelpStringList(string command, List<string> container)
        {
            container.Clear();
            if (_commands.TryGetValue(GetParent(command).ToLower(), out var list))
            {
                foreach (var cmd in list.Where(cmd => string.Equals(cmd.Command, command, StringComparison.CurrentCultureIgnoreCase)))
                {
                    container.AddRange(cmd.HelpParams.Select(help => $"{cmd.Command} {help}"));
                    return;
                }
            }
        }
        public bool DoesCompleteCommand(string command)
        {
            if (_commands.TryGetValue(GetParent(command).ToLower(), out var list))
            {
                return list.Any(cmd => string.Equals(cmd.Command, command, StringComparison.CurrentCultureIgnoreCase));
            }

            return false;
        }
        public bool ExecuteCommand(string command, string[] args)
        {
            string parent = null;
            int dotIdx = command.LastIndexOf('.');
            if (dotIdx != -1)
            {
                parent = command.Substring(0, dotIdx);
            }

            if (string.IsNullOrEmpty(parent))
            {
                return false;
            }
            
            if (_commands.TryGetValue(parent.ToLower(), out List<DebugCommand> list))
            {
                if (list.Count == 1 && list[0].Command.ToLower() == command.ToLower())
                {
                    list[0].Execute(args);
                    return true;
                }
            }

            return false;
        }
    }
}