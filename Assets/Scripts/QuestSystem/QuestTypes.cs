/*
 * Class: QuestTypes
 * Author: Yuchan Bae
 * Created: 2024년 8월 13일 화요일
 * Description: (Write DESCRIPTION)
 */

using GameplayTagSystem;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace QuestSystem
{
    public enum EQuestConditionType
    {
        None = 0,
        CollectItem = 1,   // 아이템 수집
        DefeatEnemy = 2,   // 적 처치
        Elimination = 3,   // 섬멸
        UseAbility = 4,    // 어빌리티 발동
        EquipItem = 5,     // 아이템 장착
        RescueNPC = 6,     // NPC 구하기
        TalkNPC = 7,        // NPC와 대화
    }
    
    public struct QuestNotify
    {
        public EQuestConditionType ConditionType;
        public int TargetId;
        public GameplayTag TargetTag;

        public QuestNotify(EQuestConditionType conditionType, int targetId = -1, GameplayTag targetTag = new GameplayTag())
        {
            ConditionType = conditionType;
            TargetId = targetId;
            TargetTag = targetTag;
        }
    }

    [Serializable]
    public class QuestCondition
    {
        [SerializeField] private string _conditionName;
        [SerializeField] private EQuestConditionType _conditionType;
        [SerializeField] private int _targetId = -1;
        [SerializeField] private GameplayTag _targetTag = new GameplayTag();
        [SerializeField] private int _quota = 0;

        public string ConditionName => _conditionName;
        public EQuestConditionType ConditionType => _conditionType;
        public int TargetId => _targetId;
        public GameplayTag TargetTag => _targetTag;
        public int Quota => _quota;

        public bool CheckCondition(QuestNotify questNotify)
        {
            if (questNotify.ConditionType == EQuestConditionType.None)
            {
                return false;
            }
            
            if (questNotify.ConditionType == ConditionType)
            {
                if (TargetId != -1 && TargetId == questNotify.TargetId)
                {
                    return true;
                }

                if (TargetTag.IsValid() && TargetTag == questNotify.TargetTag)
                {
                    return true;
                }
            }

            return false;
        }
    }

    [Serializable]
    public class QuestProgress
    {
        public QuestProgress(QuestCondition inCondition)
        {
            Condition = inCondition;
        }

        public QuestCondition Condition { get; private set; }

        public string ConditionName
        {
            get
            {
                if (Condition != null)
                {
                    return Condition.ConditionName;
                }

                return "Invalid Condition";
            }
        }

        private int _currentCount;

        public int CurrentCount
        {
            get
            {
                return _currentCount;
            }
            set
            {
                if (value <= TotalCount)
                {
                    _currentCount = value;
                }
                else
                {
                    _currentCount = TotalCount;
                }
            }
        }

        public int TotalCount
        {
            get
            {
                if (Condition != null)
                {
                    return Condition.Quota;
                }

                return -1;
            }
        }

        public bool IsCompleted => CurrentCount == TotalCount;
    }
    
    [Serializable]
    public class QuestInstance
    {
        public int QuestSourceId { get; private set; }
        public QuestInstance(int sourceId, QuestData inData)
        {
            QuestSourceId = sourceId;
            
            if (inData != null)
            {
                Data = inData;
                
                foreach (QuestCondition condition in Data.QuestConditions)
                {
                    QuestProgress progress = new QuestProgress(condition);
                    _questProgresses.Add(progress);
                }
            }
        }
        
        private List<QuestProgress> _questProgresses = new List<QuestProgress>();
        public QuestData Data { get; private set; }
        
        public int Id
        {
            get
            {
                if (Data != null)
                {
                    return Data.QuestId;
                }

                return -1;
            }
        }
        
        public List<QuestProgress> QuestProgresses => _questProgresses;

        public bool NotifyQuestEventAndCheck(QuestNotify notify)
        {
            bool anyProgress = false;
            foreach (QuestProgress progress in _questProgresses)
            {
                if (progress.Condition.CheckCondition(notify))
                {
                    progress.CurrentCount++;
                    anyProgress = true;
                }
            }

            return anyProgress;
        }

        public bool IsCompletedAll
        {
            get
            {
                bool isCompletedAll = true;
                foreach (var progress in _questProgresses)
                {
                    if (!progress.IsCompleted)
                    {
                        isCompletedAll = false;
                        break;
                    }
                }

                return isCompletedAll;
            }
        }

        public string GetProgressText()
        {
            string completeText = String.Empty;

            foreach (var progress in _questProgresses)
            {
                completeText += $"{progress.ConditionName} {progress.CurrentCount} / {progress.TotalCount}\n";
            }

            // 마지막 줄 바꾸기 문자 제거
            if (completeText.EndsWith("\n"))
            {
                completeText = completeText.Substring(0, completeText.Length - 1);
            }

            return completeText;
        }
    }

    [Serializable]
    public class QuestStates
    {
        public List<int> FinishedQuests = new List<int>();
        public List<int> CompletedQuests = new List<int>();
        public List<QuestInstance> WaitingQuests = new List<QuestInstance>();
        public List<QuestInstance> QuestsInProgress = new List<QuestInstance>();
    }

    [Serializable]
    public class QuestRewardItem
    {
        [SerializeField] private int _itemId = -1;
        [SerializeField] private int _amount = 1;
        public int ItemId =>_itemId;
        public int Amount => _amount;
    }
}