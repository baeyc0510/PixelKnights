/*
 * Class: Manager_Quest
 * Author: 최대원
 * Created: 2024년 4월 14일 일요일
 * Description: 퀘스트 관리 스크립트
 */

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 퀘스트를 관리하는 메니저
/// </summary>
public class Manager_Quest : IDisposable
{

    /// <summary>
    /// 이미 클리어 한 퀘스트들
    /// </summary>
    private Dictionary<string, Quest> _clearQuests = new();

    /// <summary>
    /// 수주중인 퀘스트들
    /// </summary>
    public Dictionary<string, Quest> _receiveQuests = new();

    /// <summary>
    /// 퀘스트 수주 하기
    /// </summary>
    /// <param name="questName">수주할 퀘스트의 이름</param>
    /// <returns>수주 성공 여부</returns>
    public bool ReceiveQuest(string questName)
    {

        if(_receiveQuests.ContainsKey(questName) || _clearQuests.ContainsKey(questName))
        {

            return false;

        }

        var quest = Managers.AssetManager.GetLoadedAsset<Quest>(questName);

        if (quest == null) return false;

        _receiveQuests.Add(questName, quest);

        return true;

    }
    
    /// <summary>
    /// 퀘스트 클리어 처리
    /// </summary>
    /// <param name="questName">클리어 처리할 퀘스트의 이름</param>
    public void ClearQuest(string questName)
    {

        if (_receiveQuests.TryGetValue(questName, out var quest))
        {

            if (quest.QuestClear())
            {

                _receiveQuests.Remove(questName);
                _clearQuests.Add(questName, quest);

            }

        }

    }

    /// <summary>
    /// 진척도 추가하기
    /// </summary>
    /// <param name="questName">퀘스트의 이름</param>
    /// <param name="value">추가할 값</param>
    public void AddProgress(string questName, float value)
    {

        if(_receiveQuests.TryGetValue(questName, out var quest))
        {

            quest.AddProgress(value);

        }

    }

    /// <summary>
    /// 진척도 설정하기
    /// </summary>
    /// <param name="questName">퀘스트 이름</param>
    /// <param name="value">설정할 값</param>
    public void SetProgress(string questName, float value)
    {

        if (_receiveQuests.TryGetValue(questName, out var quest))
        {

            quest.SetProgress(value);

        }

    }

    /// <summary>
    /// 특정 퀘스트를 클리어 하였는지 확인
    /// </summary>
    /// <param name="questName">퀘스트의 이름</param>
    /// <returns>클리어 여부</returns>
    public bool CheckClear(string questName)
    {

        return _clearQuests.ContainsKey(questName);

    }

    /// <summary>
    /// 특정 퀘스트를 수주하고 있는지 확인
    /// </summary>
    /// <param name="questName">퀘스트의 이름</param>
    /// <returns>수주 여부</returns>
    public bool CheckReceive(string questName)
    {

        return _receiveQuests.ContainsKey(questName);

    }

    /// <summary>
    /// Dispose시 저장 로직 호출
    /// </summary>
    public void Dispose()
    {

        var saveData = new QuestSaveData();

        foreach(var quest in _clearQuests.Values)
        {

            saveData.SaveQuest(quest.Data);

        }

        foreach (var quest in _receiveQuests.Values)
        {

            saveData.SaveQuest(quest.Data);

        }

        //문자열 파싱으로 파일에 저장

    }

}
