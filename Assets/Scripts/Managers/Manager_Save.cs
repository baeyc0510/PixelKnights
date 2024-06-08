/*
* Class: Manager_Save
* Author: 최대원
* Created: 2024년 4월 25일 목요일
* Description: 게임 데이터 저장을 관리하는 매니저
*/
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class SaveData
{

    public float MainVolume = 1;
    public float BGMVolume = 1;
    public float SFXVolume = 1;
    public bool FullScreen = true;


}

[Serializable]
public class PlayerData
{

    public int CurrentStage = 0;
    public Vector3 PlayerPos;
    public QuestSaveData QuestData;
    public EnemySaveData EnemyData;

}

[Serializable]
public class PlayerSaveData
{

    public List<PlayerData> Datas = new List<PlayerData>();

}

public class Manager_Save : IDisposable
{

    private string _savePath => Path.Combine(Application.dataPath, "SaveData");
    private string _fileName => "PlayerData";
    private string _inputFileName => "InputData";

    public SaveData Data { get ; private set; }
    public PlayerData PlayerSaveData => _playerSaveData.Datas[_currentSelectIdx];

    private PlayerSaveData _playerSaveData;
    private int _currentSelectIdx;

    public void SaveData()
    {

        Managers.FileManager?.SaveToJson(_savePath, _fileName, Data);
        Managers.FileManager?.SaveToJson(_savePath, $"{_fileName}_Save", _playerSaveData);

    }

    public void SaveInputData(string value)
    {

        Managers.FileManager.Save(_savePath, _inputFileName, value);

    }

    public PlayerSaveData GetAllData()
    {

        return _playerSaveData;

    }

    public void LoadData()
    {

        Data = Managers.FileManager.FileLoadToJson<SaveData>(_savePath, _fileName);
        _playerSaveData = Managers.FileManager.FileLoadToJson<PlayerSaveData>(_savePath, $"{_fileName}_Save");

        if (Data == null)
        {

            Data = new();

        }

        if(_playerSaveData == null)
        {

            _playerSaveData = new();

        }

        int width = Screen.width;
        int height = Screen.height;
        Screen.SetResolution(width, height, Data.FullScreen);

    }

    public void SelectChange(int idx)
    {

        if(_playerSaveData.Datas.Count <= idx)
        {

            _playerSaveData.Datas.Add(new());

        }
        _currentSelectIdx = idx;

    }

    public string LoadInputData()
    {

        return Managers.FileManager.FileLoad(_savePath, _inputFileName);

    }

    public void ResetData()
    {

        Data = new();

        Managers.SoundManager.ResetVolume();
        SaveData();
        SaveInputData(string.Empty);

    }

    public void Dispose()
    {

        SaveData();

    }

}
