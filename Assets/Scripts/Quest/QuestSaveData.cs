/*
* Struct: QuestSaveData
* Author: 최대원
* Created: 2024년 4월 15일 월요일
* Description: 수주한 퀘스트를 저장하는 데이터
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

        public string QuestName;
        public float QuestProgress;
        public bool IsClear;

    }

    public List<SaveData> SaveDatas;

    /// <summary>
    /// 퀘스트를 SaveData형식으로 변환하여 저장
    /// </summary>
    /// <param name="data">퀘스트의 데이터</param>
    public void SaveQuest(QuestData data)
    {

        var saveData = new SaveData()
        {

            QuestName = data.QuestName,
            QuestProgress = data.QuestProgress,
            IsClear = data.IsClear

        };

        SaveDatas.Add(saveData);

    }

}