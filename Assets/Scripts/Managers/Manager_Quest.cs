/*
 * Class: Manager_Quest
 * Author: 최대원
 * Created: 2024년 4월 14일 일요일
 * Description: 퀘스트를 관리하는 메니저
 */

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 퀘스트 관리 스크립트
/// </summary>
public class Manager_Quest : IDisposable
{

    /// <summary>
    /// 클리어 한 퀘스트
    /// </summary>
    private Dictionary<string, Quest> _clearQuests = new();

    /// <summary>
    /// 수주 한 퀘스트
    /// </summary>
    public Dictionary<string, Quest> _receiveQuests = new();

    /// <summary>
    /// 퀘스트 수주
    /// </summary>
    /// <param name="questName">�퀘스트 이름</param>
    /// <returns>수주 성공여부</returns>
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
    /// 퀘스트 클리어
    /// </summary>
    /// <param name="questName">퀘스트 이름</param>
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
    /// 진척도 더하기
    /// </summary>
    /// <param name="questName">퀘스트 이름</param>
    /// <param name="value">더할 값</param>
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
    /// 클리어 여부 확인
    /// </summary>
    /// <param name="questName">퀘스트 이름</param>
    /// <returns>클리어 여부</returns>
    public bool CheckClear(string questName)
    {

        return _clearQuests.ContainsKey(questName);

    }

    /// <summary>
    /// 수주 여부 확인
    /// </summary>
    /// <param name="questName">퀘스트 이름</param>
    /// <returns>수주 여부</returns>
    public bool CheckReceive(string questName)
    {

        return _receiveQuests.ContainsKey(questName);

    }

    /// <summary>
    /// Dispose시 저장로직 호출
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

        //직렬화 해서 파일로 저장

    }

}
