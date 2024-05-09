/*
* Class: ClearAllEnemyDie
* Author: 최대원
* Created: 2024년 5월 08일 수요일
* Description: 설정된 모든 적이 죽으면 퀘스트가 클리어되도록
*/

using AbilitySystem;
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

            var compo = item.GetComponent<AbilitySystemComponent>();

            var handle = compo.RegisterWaitEvent(Event.EEventNames.Die, (evt) =>
            {

                _releaseHandle[compo].Invoke();
                _releaseHandle.Remove(compo);
                _targets.Remove(item);

                CheckClear();

            });

            _releaseHandle.Add(compo, handle);

        }

    }

    private void CheckClear()
    {

        if (_targets.Count > 0) return;

        ClearQuest();

    }

}
