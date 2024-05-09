/*
 * Class: Manager_Quest
 * Author: 최대원
 * Created: 2024년 4월 14일 일요일
 * Description: 퀘스트를 관리하는 메니저
 */

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

/// <summary>
/// 퀘스트 관리 스크립트
/// </summary>
public class Manager_Quest : IDisposable
{

    /// <summary>
    /// 수주중인 퀘스트가 바뀜
    /// </summary>
    public event Action OnReceiveQuestChanged;

    /// <summary>
    /// 클리어한 퀘스트가 바뀜
    /// </summary>
    public event Action OnClearQuestChanged;

    /// <summary>
    /// 퀘스트 저장파일의 경로
    /// </summary>
    private string _qusetSavePath => Path.Combine(Application.dataPath, "SaveData");

    /// <summary>
    /// 퀘스트 저장파일의 이름
    /// </summary>
    private string _questSaveFileName => "QusetSave";

    /// <summary>
    /// 클리어 한 퀘스트
    /// </summary>
    private Dictionary<string, QuestData> _clearQuests = new();

    /// <summary>
    /// 수주 한 퀘스트
    /// </summary>
    private Dictionary<string, QuestData> _receiveQuests = new();

    private bool _isDisposed;
    
    /// <summary>
    /// 파일에서 저장 데이터를 읽어옴
    /// </summary>
    public void Load() 
    {

        var saveData = Managers.FileManager.FileLoadToJson<QuestSaveData>(_qusetSavePath, _questSaveFileName);

        _clearQuests.Clear();
        _receiveQuests.Clear();
        _isDisposed = false;

        if(saveData.SaveDatas != null)
        {

            foreach(var item in saveData.SaveDatas)
            {

                LoadQuestData(item);

            }

        }

    }


    /// <summary>
    /// 저장데이터를 기반으로 퀘스트를 로드
    /// </summary>
    /// <param name="data">저장 데이터</param>
    private void LoadQuestData(QuestSaveData.SaveData data)
    {

        var quset = Managers.AssetManager.GetLoadedAsset<QuestData>(data.QuestName);

        quset = UnityEngine.Object.Instantiate(quset);

        quset.Data.IsClear = data.IsClear;
        quset.SetProgress(data.QuestProgress);

#if UNITY_EDITOR

        Debug.Log($"퀘스트 데이터 로딩 : {quset.Data.QuestName}, {quset.Data.QuestProgress}, {quset.Data.IsClear}");

#endif

        if (quset.Data.IsClear)
        {

            _clearQuests.Add(data.QuestName, quset);

        }
        else
        {

            _receiveQuests.Add(data.QuestName, quset);

        }

    }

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

        //var quest = Managers.AssetManager.GetLoadedAsset<Quest>(questName);
        //var quest = Managers.DataManager.GetQuestData(0); // Temp, 퀘스트를 string tupe name이 아닌 int type ID로 관리할 것
        
        var quest = Managers.ObjectManager.Instantiate<QuestData>(questName); 

        quest = UnityEngine.Object.Instantiate(quest);

        if (quest == null) return false;

        _receiveQuests.Add(questName, quest);
        OnReceiveQuestChanged?.Invoke();

        return true;

    }
    
    /// <summary>
    /// 퀘스트 클리어
    /// </summary>
    /// <param name="questName">퀘스트 이름</param>
    public bool ClearQuest(string questName)
    {

        if (_receiveQuests.TryGetValue(questName, out var quest))
        {

            if (quest.QuestClear())
            {

                _receiveQuests.Remove(questName);
                _clearQuests.Add(questName, quest);

                OnReceiveQuestChanged?.Invoke();
                OnClearQuestChanged?.Invoke();

                return true;

            }

        }

        return false;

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
    /// 수주중인 퀘스트를 가져온다
    /// </summary>
    /// <returns>수주중인 퀘스트</returns>
    public List<QuestData> GetReceiveQuest()
    {

        return _receiveQuests.Values.ToList();

    }

    /// <summary>
    /// 클리어한 퀘스트를 가져온다
    /// </summary>
    /// <returns>클리어한 퀘스트</returns>
    public List<QuestData> GetClearQuest()
    {

        return _clearQuests.Values.ToList();

    }

    /// <summary>
    /// 클리어나 수주중인지 확인
    /// </summary>
    /// <returns></returns>
    public bool CheckClearOrRecv(string questName)
    {

        return _clearQuests.ContainsKey(questName) || _receiveQuests.ContainsKey(questName);

    }

    /// <summary>
    /// Dispose시 저장로직 호출
    /// </summary>
    public void Dispose()
    {

        if (_isDisposed) return;

        _isDisposed = true;

        var saveData = new QuestSaveData();

        foreach(var quest in _clearQuests.Values)
        {

            saveData.SaveQuest(quest.Data);

        }

        foreach (var quest in _receiveQuests.Values)
        {

            saveData.SaveQuest(quest.Data);

        }

        Managers.FileManager?.SaveToJson(_qusetSavePath, _questSaveFileName, saveData);
        _clearQuests.Clear();
        _receiveQuests.Clear();

    }

}
