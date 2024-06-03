/*
 * Class: Manager_Quest
 * Author: 최대원
 * Created: 2024년 4월 14일 일요일
 * Description: 퀘스트를 관리하는 메니저
 */

using Sound;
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
    private Dictionary<int, QuestDataSO> _clearQuests = new();

    /// <summary>
    /// 수주 한 퀘스트
    /// </summary>
    private Dictionary<int, QuestDataSO> _receiveQuests = new();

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

        return; //빌드 테스트에는 저장 안되게

        // if(saveData.SaveDatas != null)
        // {
        //
        //     foreach(var item in saveData.SaveDatas)
        //     {
        //
        //         LoadQuestData(item);
        //
        //     }
        //
        // }

    }


    /// <summary>
    /// 저장데이터를 기반으로 퀘스트를 로드
    /// </summary>
    /// <param name="data">저장 데이터</param>
    private void LoadQuestData(QuestSaveData.SaveData data)
    {

        // var quset = Managers.AssetManager.GetLoadedAsset<QuestData>(data.QuestName);
        //
        // quset = UnityEngine.Object.Instantiate(quset);

        var quset = Managers.ObjectManager.Instantiate<QuestDataSO>(data.QuestName);

        quset.Data.IsClear = data.IsClear;
        quset.SetProgress(data.QuestProgress);

#if UNITY_EDITOR

        Debug.Log($"퀘스트 데이터 로딩 : {quset.Data.QuestName}, {quset.Data.QuestProgress}, {quset.Data.IsClear}");

#endif

        if (quset.Data.IsClear)
        {

            _clearQuests.Add(data.QuestId, quset);

        }
        else
        {

            _receiveQuests.Add(data.QuestId, quset);

        }

    }

    /// <summary>
    /// 퀘스트 수주
    /// </summary>
    /// <param name="questName">�퀘스트 이름</param>
    /// <returns>수주 성공여부</returns>
    public bool ReceiveQuest(int questId)
    {

        if(_receiveQuests.ContainsKey(questId) || _clearQuests.ContainsKey(questId))
        {

            return false;

        }

        //var quest = Managers.AssetManager.GetLoadedAsset<Quest>(questName);
        var quest = Managers.DataManager.GetQuestData(questId); // Temp, 퀘스트를 string tupe name이 아닌 int type ID로 관리할 것

        //var quest = Managers.ObjectManager.Instantiate<QuestData>(questName); 

        quest = UnityEngine.Object.Instantiate(quest);

        if (quest == null) return false;

        _receiveQuests.Add(questId, quest);
        OnReceiveQuestChanged?.Invoke();
        Managers.SoundManager.PlaySound(AddressTable.SoundAddress("Quest_Receive"), ESoundType.SFX);

        return true;

    }
    
    /// <summary>
    /// 퀘스트 클리어
    /// </summary>
    /// <param name="questName">퀘스트 이름</param>
    public bool ClearQuest(int questId)
    {

        if (_receiveQuests.TryGetValue(questId, out var quest))
        {

            if (quest.QuestClear())
            {

                _receiveQuests.Remove(questId);
                _clearQuests.Add(questId, quest);
                Managers.SoundManager.PlaySound(AddressTable.SoundAddress("Quest_Clear"), ESoundType.SFX);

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
    public void AddProgress(int questId, float value)
    {

        if(_receiveQuests.TryGetValue(questId, out var quest))
        {

            quest.AddProgress(value);

        }

    }

    /// <summary>
    /// 진척도 설정하기
    /// </summary>
    /// <param name="questName">퀘스트 이름</param>
    /// <param name="value">설정할 값</param>
    public void SetProgress(int questId, float value)
    {

        if (_receiveQuests.TryGetValue(questId, out var quest))
        {

            quest.SetProgress(value);

        }

    }

    /// <summary>
    /// 클리어 여부 확인
    /// </summary>
    /// <param name="questName">퀘스트 이름</param>
    /// <returns>클리어 여부</returns>
    public bool CheckClear(int questId)
    {

        return _clearQuests.ContainsKey(questId);

    }

    /// <summary>
    /// 수주 여부 확인
    /// </summary>
    /// <param name="questName">퀘스트 이름</param>
    /// <returns>수주 여부</returns>
    public bool CheckReceive(int questId)
    {

        return _receiveQuests.ContainsKey(questId);

    }

    /// <summary>
    /// 수주중인 퀘스트를 가져온다
    /// </summary>
    /// <returns>수주중인 퀘스트</returns>
    public List<QuestDataSO> GetReceiveQuest()
    {

        return _receiveQuests.Values.ToList();

    }

    /// <summary>
    /// 클리어한 퀘스트를 가져온다
    /// </summary>
    /// <returns>클리어한 퀘스트</returns>
    public List<QuestDataSO> GetClearQuest()
    {

        return _clearQuests.Values.ToList();

    }

    /// <summary>
    /// 클리어나 수주중인지 확인
    /// </summary>
    /// <returns></returns>
    public bool CheckClearOrRecv(int questId)
    {

        return CheckClear(questId) || CheckReceive(questId);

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
