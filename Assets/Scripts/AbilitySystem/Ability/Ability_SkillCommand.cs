/*
 * Class: Ability_SkillCommand
 * Author: Yuchan Bae
 * Created: 2024년 4월 19일 금요일
 * Description: 커맨드 입력을 받아 스킬을 활성시키는 패시프 어빌리티
 */

using System;
using System.Collections.Generic;
using UnityEngine;
using Utils.GameplayTags;

namespace AbilitySystem.Ability
{
    [System.Serializable]
    public struct SkillCommand
    {
        // 커맨드를 입력했을 때 활성화할 어빌리티
        public AbilitySpec SkillSpec;
        // 스킬 커맨드의 정의
        public List<KeyCode> CommandSequence;

        public SkillCommand(AbilitySpec skillSpec, List<KeyCode> sequence)
        {
            SkillSpec = skillSpec;
            CommandSequence = sequence;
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
        private Queue<KeyCode> _inputQueue = new Queue<KeyCode>();
        public float BufferTime = 1.5f; // 입력 버퍼 시간
        private float _bufferTimer = 0.0f;
        public int MaxBufferLength = 5; // 버퍼 최대 길이
        public CommandActivationConfig ActivationConfig;
        private AbilitySpec _waitingAbilitySpec = new AbilitySpec();
        private float _waitActivationTimer = 0.0f;

        protected override void Init(AbilitySystemComponent ownerASC, AbilitySpec spec)
        {
            base.Init(ownerASC, spec);
            AbilityType = EAbilityActivationType.Passive;
        }

        protected override void UpdateAbility()
        {
            base.UpdateAbility();
            
            _bufferTimer += Time.deltaTime;

            // 버퍼 시간 초과 시 입력 초기화
            if (_bufferTimer > BufferTime)
            {
                _inputQueue.Clear();
                _bufferTimer = 0;
            }

            BufferInput();
            CheckAndActivate();
            TryActivateWaitingAbility();
        }
        
        // 플레이어의 입력을 입력큐에 버퍼링
        void BufferInput()
        {
            foreach (KeyCode kcode in Enum.GetValues(typeof(KeyCode)))
            {
                if (Input.GetKeyDown(kcode))
                {
                    // 입력 큐가 최대 길이를 초과하는 경우, 가장 오래된 입력을 제거
                    if (_inputQueue.Count >= MaxBufferLength)
                    {
                        _inputQueue.Dequeue();
                    }

                    _inputQueue.Enqueue(kcode);
                    _bufferTimer = 0; // 입력 시간 초기화
                }
            }
        }
        // 입력 큐의 내용을 확인하여 커맨드 목록 중 일치하는 커맨드가 있으면 해당 어빌리티 활성화 시도, 활성화 실패시 WaitingAbility로 등록
        private void CheckAndActivate()
        {
            foreach (var commandDef in SkillCommands)
            {
                if (MatchesSequence(commandDef.CommandSequence))
                {
                    if(OwnerASC.IsActivatable(commandDef.SkillSpec))
                    {
                        OwnerASC.CancelAbilityByTag(ActivationConfig.AbilityTagsToCancel);
                        OwnerASC.ActivateAbility(commandDef.SkillSpec);
                    }
                    else
                    {
                        _waitingAbilitySpec = commandDef.SkillSpec;
                        _waitActivationTimer = 0.0f;
                    }
                    
                    _inputQueue.Clear();
                    break;
                }
            }
        }
        
        // 입력큐를 슬라이딩 윈도우 방식으로 확인하며 일치하는 커맨드가 있는지 확인
        private bool MatchesSequence(List<KeyCode> commandSequence)
        {
            // 큐에서 배열로 변환
            KeyCode[] inputArray = _inputQueue.ToArray();
            int sequenceLength = commandSequence.Count;
            int inputLength = inputArray.Length;

            // 입력 버퍼의 길이가 커맨드 시퀀스보다 짧을 경우, 매치 실패
            if (inputLength < sequenceLength) return false;

            // 슬라이딩 윈도우
            for (int startIndex = 0; startIndex <= inputLength - sequenceLength; startIndex++)
            {
                bool isMatch = true;
                for (int i = 0; i < sequenceLength; i++)
                {
                    if (inputArray[startIndex + i] != commandSequence[i])
                    {
                        isMatch = false;
                        break;
                    }
                }
                if (isMatch) return true;
            }
            return false;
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
    }
}