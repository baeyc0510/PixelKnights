/*
* Struct: QuestSaveData
* Author: 최대원
* Created: 2024년 4월 15일 월요일
* Description: 퀘스트 저장 데이터
*/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct QuestSaveData
{

    [System.Serializable]
    public struct SaveData
    {

        public int QuestId;
        public string QuestName;
        public float QuestProgress;
        public bool IsClear;

    }

    public List<SaveData> SaveDatas;

    /// <summary>
    /// 퀘스트 데이터를 저장
    /// </summary>
    /// <param name="data">저장 할 데이터</param>
    public void SaveQuest(QuestInstance data)
    {

        if(SaveDatas == null) SaveDatas = new List<SaveData>();

        var saveData = new SaveData()
        {

            QuestId = data.QuestId,
            QuestName = data.QuestName,
            QuestProgress = data.QuestProgress,
            IsClear = data.IsClear

        };

        SaveDatas.Add(saveData);

    }

}