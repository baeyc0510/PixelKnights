/*
 * Class: Ability_SkillCommand
 * Author: Yuchan Bae
 * Created: 2024년 4월 19일 금요일
 * Description: 커맨드 입력을 받아 스킬을 활성시키는 패시프 어빌리티
 */

using CustomEvents;
using Inputs;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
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
    [Serializable]
    public struct CommandDef
    {
        // 이벤트 타입
        [Tooltip("커맨드 이벤트 타입")]
        public ECommandBufferPolicy BufferPolicy;
        // BufferPolicy가 OnAbilityActivate 혹은 OnAbilityEnd인 경우
        [Tooltip("BufferPolicy가 OnAbilityActivate 혹은 OnAbilityEnd인 경우, 어떤 어빌리티의 이벤트를 수신할지 선택")]
        public EGameplayTag AbilityTag;
        // BufferPolicy가 KeyPressed 혹은 KeyReleased인 경우
        [Tooltip("BufferPolicy가 KeyPressed 혹은 KeyReleased인 경우, 어떤 입력 이벤트를 수신할지 선택")]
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
    
    [Serializable]
    public class SkillCommand
    {
        // 스킬 커맨드 판정에 영향을 주는 커맨드 이벤트 목록
        [Tooltip("스킬 커맨드 판정에 영향을 주는 커맨드 이벤트 목록")]
        public List<CommandDef> CommandsToCapture = new List<CommandDef>();
        // 커맨드를 입력했을 때 활성화할 어빌리티
        [Tooltip("커맨드를 입력했을 때 활성화할 어빌리티")]
        public AbilitySpec SkillSpec;
        // 스킬 커맨드의 정의
        [Tooltip("스킬 커맨드의 정의")]
        public List<CommandDef> CommandSequence = new List<CommandDef>();
        
        private HashSet<CommandDef> _commandsToCapture = new HashSet<CommandDef>();
        // 판정해야하는 커맨드의 인덱스
        private int _currentIndex;
        // 커맨드 성공 여부
        private bool _complete;
        
        public void Init()
        {
            foreach (var commandDef in CommandsToCapture)
            {
                _commandsToCapture.Add(commandDef);
            }
        }
        
        /// <summary>
        /// 커맨드 이벤트를 전달
        /// </summary>
        /// <param name="currentCommand">발생한 커맨드 이벤트</param>
        public void InvokeCommand(CommandDef currentCommand)
        {
            if (!_commandsToCapture.Contains(currentCommand))
            {
                return;
            }

            if (CommandSequence[_currentIndex] == currentCommand)
            {
                _currentIndex++;
                
                // 커맨드 성공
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

        /// <summary>
        /// 커맨드 성공 여부 반환
        /// </summary>
        /// <returns>커맨드 성공 상태</returns>
        public bool DoesComplete()
        {
            return _complete;
        }

        /// <summary>
        /// 커맨드 입력 초기화
        /// </summary>
        public void Reset()
        {
            _currentIndex = 0;
            _complete = false;
        }
    }
    [Serializable]
    public struct CommandActivationConfig
    {
        //커맨드 스킬을 활성화할 때 캔슬시킬 어빌리티의 태그 목록
        public GameplayTagContainer AbilityTagsToCancel;
        // 커맨드 스킬의 활성화가 Block되었을 경우 MaxWaitTime만큼 커맨드 스킬의 활성화를 재시도할 수 있음
        public float MaxWaitTime;
    }
    
    public class Ability_SkillCommand : AbilityBase
    {
        [Tooltip("스킬 커맨드 정의 목록")]
        public List<SkillCommand> SkillCommands;
        [Tooltip("입력 버퍼 시간")]
        public float BufferTime = 1.5f;
        private float _bufferTimer;
        [Tooltip("커맨드 입력에 성공한 스킬 활성화 설정")]
        public CommandActivationConfig ActivationConfig;
        private AbilitySpec _waitingAbilitySpec;
        private float _waitActivationTimer;
        private HashSet<CommandDef> _defs = new HashSet<CommandDef>();

        private Dictionary<CommandDef, Action<InputAction.CallbackContext>> _handles =
            new Dictionary<CommandDef, Action<InputAction.CallbackContext>>();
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
            
            // 이벤트 콜백 바인딩
            foreach (var commandDef in _defs)
            {
                if (commandDef.BufferPolicy == ECommandBufferPolicy.OnKeyPressed && commandDef.InputAction != EInputAction.None)
                {
                    Action<InputAction.CallbackContext> action = (context) => { InvokeCommand(commandDef); };
                    _handles.Add(commandDef, action);
                    Managers.InputManager.BindActionPerformed("Gameplay",commandDef.InputAction, action);
                }
                else if (commandDef.BufferPolicy == ECommandBufferPolicy.OnKeyReleased && commandDef.InputAction != EInputAction.None)
                {
                    Action<InputAction.CallbackContext> action = (context) => { InvokeCommand(commandDef); };
                    _handles.Add(commandDef, action);
                    Managers.InputManager.BindActionCanceled("Gameplay",commandDef.InputAction, action);
                }
                else if (commandDef.BufferPolicy == ECommandBufferPolicy.OnAbilityActivate)
                {
                    WaitEvent(EEventNames.OnActivateAbility, (evt) =>
                    {
                        if (evt is AbilityEvent abilityEvent)
                        {
                            if (abilityEvent.AbilityTags.MatchesExact(commandDef.AbilityTag))
                            {
                                InvokeCommand(commandDef);
                            }
                        }
                    });
                }
                else if (commandDef.BufferPolicy == ECommandBufferPolicy.OnAbilityEnd)
                {
                    WaitEvent(EEventNames.OnEndAbility, (evt) =>
                    {
                        if (evt is AbilityEvent abilityEvent)
                        {
                            if (abilityEvent.AbilityTags.MatchesExact(commandDef.AbilityTag))
                            {
                                InvokeCommand(commandDef);
                            }
                        }
                    });
                }
            }
        }

        // 수신한 커맨드 이벤트를 전달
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
            
            foreach (SkillCommand skillCommand in SkillCommands)
            {
                if (skillCommand.DoesComplete())
                {
                    var spec = OwnerASC.GetActivationInfo(skillCommand.SkillSpec);
                    if (spec == null)
                    {
                        Debug.Log("Invalid Skill Spec");
                        continue;
                    }
                    
                    if (spec.CoolTimeRemaining > 0.0001f)
                    {
                        skillCommand.Reset();
                        continue;
                    }
                    if(OwnerASC.IsActivatable(skillCommand.SkillSpec))
                    {
                        OwnerASC.CancelAbilityByTag(ActivationConfig.AbilityTagsToCancel);
                        OwnerASC.TryActivateAbility(skillCommand.SkillSpec);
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
                foreach (SkillCommand skillCommand in SkillCommands)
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
                        OwnerASC.TryActivateAbility(_waitingAbilitySpec);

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
            
            // 콜백 제거
            foreach ((CommandDef commandDef,Action<InputAction.CallbackContext> callback)in _handles)
            {
                if (commandDef.BufferPolicy == ECommandBufferPolicy.OnKeyPressed && commandDef.InputAction != EInputAction.None)
                {
                    Managers.InputManager?.ReleaseActionPerformed("Gameplay",commandDef.InputAction, callback);
                }
                else if (commandDef.BufferPolicy == ECommandBufferPolicy.OnKeyReleased && commandDef.InputAction != EInputAction.None)
                {
                    Managers.InputManager?.ReleaseActionCanceled("Gameplay",commandDef.InputAction, callback);
                }
            }
        }
    }
}