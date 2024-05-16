/*
* Class: ClearAllEnemyDie
* Author: 최대원
* Created: 2024년 5월 08일 수요일
* Description: 설정된 모든 적이 죽으면 퀘스트가 클리어되도록
*/

using AbilitySystem;
using CustomEvents;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearAllEnemyDie : QuestClearCondition
{

    [SerializeField] private List<GameObject> _targets = new();

    private Dictionary<AbilitySystemComponent, Action> _releaseHandle = new();
 
    private void Start()
    {
        
        foreach(var item in _targets)
        {

            var targetAsc = item.GetComponent<AbilitySystemComponent>();

            if (targetAsc == null)
            {
                continue;
            }
            
            var handle = targetAsc.RegisterWaitEvent(EEventNames.Die, (evt) =>
            {
                _releaseHandle[targetAsc].Invoke();
                _releaseHandle.Remove(targetAsc);
                _targets.Remove(item);

                CheckClear();

            });

            _releaseHandle.Add(targetAsc, handle);

        }

    }

    private void CheckClear()
    {

        if (_targets.Count > 0) return;

        ClearQuest();

    }

}
