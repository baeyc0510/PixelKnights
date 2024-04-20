/*
 * Class: Ability_SkillCommand
 * Author: Yuchan Bae
 * Created: 2024년 4월 19일 금요일
 * Description: 커맨드 입력을 받아 스킬을 활성시키는 패시프 어빌리티
 */

using Inputs;
using System;
using System.Collections.Generic;
using UnityEngine;
using Utils;
using Utils.GameplayTags;

namespace AbilitySystem.Ability
{
    public enum ECommandBufferPolicy
    {
        OnAbilityActivate,
        OnAbilityEnd,
        OnKeyPressed,
        OnKeyReleased
    }
    [System.Serializable]
    public struct CommandDef
    {
        public ECommandBufferPolicy BufferPolicy;
        // BufferPolicy가 OnAbilityActivate 혹은 OnAbilityEnd인 경우
        public EGameplayTag AbilityTag;
        // BufferPolicy가 KeyPressed 혹은 KeyReleased인 경우
        public EInputAction InputAction;

        public static bool operator ==(CommandDef a, CommandDef b)
        {
            if (a.BufferPolicy != b.BufferPolicy)
            {
                return false;
            }
            if(a.BufferPolicy == ECommandBufferPolicy.OnAbilityActivate || a.BufferPolicy == ECommandBufferPolicy.OnAbilityEnd)
            {
                if (a.AbilityTag == b.AbilityTag)
                {
                    return true;
                }
            }
            else if (a.BufferPolicy == ECommandBufferPolicy.OnKeyPressed || a.BufferPolicy == ECommandBufferPolicy.OnKeyReleased)
            {
                if (a.InputAction == b.InputAction)
                {
                    return true;
                }
            }

            return false;
        }

        public static bool operator !=(CommandDef a, CommandDef b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj is CommandDef other)
            {
                return this == other;
            }

            return false;
        }

        public override int GetHashCode()
        {
            if (BufferPolicy == ECommandBufferPolicy.OnAbilityActivate || BufferPolicy == ECommandBufferPolicy.OnAbilityEnd)
            {
                return HashCode.Combine(BufferPolicy, AbilityTag);
            }
            else
            {
                return HashCode.Combine(BufferPolicy,InputAction);    
            }
        }
    }
    
    [System.Serializable]
    public class SkillCommand
    {
        public List<CommandDef> CommandsToCapture = new List<CommandDef>();
        // 커맨드를 입력했을 때 활성화할 어빌리티
        public AbilitySpec SkillSpec;
        // 스킬 커맨드의 정의
        public List<CommandDef> CommandSequence = new List<CommandDef>();
        
        private HashSet<CommandDef> _commandsToCapture = new HashSet<CommandDef>();
        private int _currentIndex = 0;
        private bool _complete = false;
        
        public void Init()
        {
            foreach (var commandDef in CommandsToCapture)
            {
                _commandsToCapture.Add(commandDef);
            }
        }
        
        public void InvokeCommand(CommandDef currentCommand)
        {
            if (!_commandsToCapture.Contains(currentCommand))
            {
                return;
            }

            if (CommandSequence[_currentIndex] == currentCommand)
            {
                _currentIndex++;
                
                if (_currentIndex == CommandSequence.Count)
                {
                    _complete = true;
                    _currentIndex = 0;
                }
            }
            else
            {
                Reset();
            }
        }

        public bool DoesComplete()
        {
            return _complete;
        }

        public void Reset()
        {
            _currentIndex = 0;
            _complete = false;
        }
    }
    [System.Serializable]
    public struct CommandActivationConfig
    {
        //커맨드 스킬을 활성화할 때 캔슬시킬 어빌리티의 태그 목록
        public GameplayTagContainer AbilityTagsToCancel;
        // 커맨드 스킬의 활성화가 Block되었을 경우 MaxWaitTime만큼 커맨드 스킬의 활성화를 재시도할 수 있음
        public float MaxWaitTime;
    }
    
    public class Ability_SkillCommand : AbilityBase
    {
        public List<SkillCommand> SkillCommands;
        public float BufferTime = 1.5f; // 입력 버퍼 시간
        private float _bufferTimer = 0.0f;
        public CommandActivationConfig ActivationConfig;
        private AbilitySpec _waitingAbilitySpec = new AbilitySpec();
        private float _waitActivationTimer = 0.0f;
        private HashSet<CommandDef> _defs = new HashSet<CommandDef>();
        public override void Init(AbilitySystemComponent ownerASC, AbilitySpec spec)
        {
            base.Init(ownerASC, spec);
            AbilityType = EAbilityActivationType.Passive;
            
            foreach (var skillCommand in SkillCommands)
            {
                skillCommand.Init();
                OwnerASC.GiveAbility(skillCommand.SkillSpec);

                foreach (var commandDef in skillCommand.CommandsToCapture)
                {
                    _defs.Add(commandDef);
                }
            }
            
            foreach (var commandDef in _defs)
            {
                if (commandDef.BufferPolicy == ECommandBufferPolicy.OnKeyPressed && commandDef.InputAction != EInputAction.None)
                {
                    Managers.InputManager.BindActionPerformed(commandDef.InputAction, (context) =>
                    {
                        InvokeCommand(commandDef);
                    });
                }
                else if (commandDef.BufferPolicy == ECommandBufferPolicy.OnKeyReleased && commandDef.InputAction != EInputAction.None)
                {
                    Managers.InputManager.BindActionCanceled(commandDef.InputAction, (context) =>
                    {
                        InvokeCommand(commandDef);
                    });
                }
                else if (commandDef.BufferPolicy == ECommandBufferPolicy.OnAbilityActivate)
                {
                    WaitEvent(EEventNames.AbilityNotify, (evt) =>
                    {
                        if (evt is AbilityEvent abilityEvent && abilityEvent.NotifyType == EAbilityNotifyType.OnActivate)
                        {
                            if (abilityEvent.AbilityTags.ContainsExact(commandDef.AbilityTag))
                            {
                                InvokeCommand(commandDef);
                            }
                        }
                    });
                }
                else if (commandDef.BufferPolicy == ECommandBufferPolicy.OnAbilityEnd)
                {
                    WaitEvent(EEventNames.AbilityNotify, (evt) =>
                    {
                        if (evt is AbilityEvent abilityEvent && abilityEvent.NotifyType == EAbilityNotifyType.OnEnd)
                        {
                            if (abilityEvent.AbilityTags.ContainsExact(commandDef.AbilityTag))
                            {
                                InvokeCommand(commandDef);
                            }
                        }
                    });
                }
            }
        }

        private void InvokeCommand(CommandDef commandDef)
        {
            foreach (var skillCommand in SkillCommands)
            {
                skillCommand.InvokeCommand(commandDef);
            }
            _bufferTimer = 0; // 입력 시간 초기화
        }
        
        protected override void UpdateAbility()
        {
            base.UpdateAbility();
            
            _bufferTimer += Time.deltaTime;

            // 시간 초과 시 입력 초기화
            if (_bufferTimer > BufferTime)
            {
                foreach (var skillCommand in SkillCommands)
                {
                    skillCommand.Reset();
                }
                _bufferTimer = 0;
            }
            
            CheckAndActivate();
            TryActivateWaitingAbility();
        }
        
        // 커맨드 목록 중 일치하는 커맨드가 있으면 해당 어빌리티 활성화 시도, 활성화 실패시 WaitingAbility로 등록
        private void CheckAndActivate()
        {
            bool existCompleted = false;
            
            foreach (var skillCommand in SkillCommands)
            {
                if (skillCommand.DoesComplete())
                {
                    if (OwnerASC.GetActivationInfo(skillCommand.SkillSpec).CoolTimeRemaining > 0.0001f)
                    {
                        skillCommand.Reset();
                        continue;
                    }
                    if(OwnerASC.IsActivatable(skillCommand.SkillSpec))
                    {
                        OwnerASC.CancelAbilityByTag(ActivationConfig.AbilityTagsToCancel);
                        OwnerASC.ActivateAbility(skillCommand.SkillSpec);
                    }
                    else
                    {
                        _waitingAbilitySpec = skillCommand.SkillSpec;
                        _waitActivationTimer = 0.0f;
                    }

                    existCompleted = true;
                    break;
                }
            }

            if (existCompleted)
            {
                foreach (var skillCommand in SkillCommands)
                {
                    skillCommand.Reset();
                }
            }
        }
        
        // WaitingAbility의 활성을 시도
        private bool TryActivateWaitingAbility()
        {
            if (_waitingAbilitySpec.IsValid())
            {
                _waitActivationTimer += Time.deltaTime;

                if (_waitActivationTimer <= ActivationConfig.MaxWaitTime)
                {
                    if(OwnerASC.IsActivatable(_waitingAbilitySpec))
                    {
                        OwnerASC.CancelAbilityByTag(ActivationConfig.AbilityTagsToCancel);
                        OwnerASC.ActivateAbility(_waitingAbilitySpec);

                        return true;
                    }
                }
                else
                {
                    _waitingAbilitySpec = new AbilitySpec();
                    _waitActivationTimer = 0.0f;
                }
                
            }

            return false;
        }

        protected override void OnEndAbility()
        {
            base.OnEndAbility();
            
            foreach (var def in _defs)
            {
                if (def.BufferPolicy == ECommandBufferPolicy.OnKeyPressed && def.InputAction != EInputAction.None)
                {
                    Managers.InputManager.ReleaseActionPerformed(def.InputAction, (context) =>
                    {
                        InvokeCommand(def);
                    });
                }
                else if (def.BufferPolicy == ECommandBufferPolicy.OnKeyReleased && def.InputAction != EInputAction.None)
                {
                    Managers.InputManager.ReleaseActionCanceled(def.InputAction, (context) =>
                    {
                        InvokeCommand(def);
                    });
                }
            }
        }
    }
}