/*
* Class: Manager_Save
* Author: 최대원
* Created: 2024년 4월 25일 목요일
* Description: 게임 데이터 저장을 관리하는 매니저
*/
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class Configs
{
    public float MainVolume = 1;
    public float BGMVolume = 1;
    public float SFXVolume = 1;
    public bool FullScreen = true;
    public string InputBindings = String.Empty;
}

[Serializable]
public class GameSave
{
    public DateTime CreatedTime;
    public GameState SavedGameState;
    public string CurrentStageName => SavedGameState.StageName;
    
    public GameSave()
    {
        CreatedTime = DateTime.Now;
        SavedGameState = new GameState();
    }
}

public class GameSaveFiles
{
    public List<GameSave> GameSaves;

    public GameSave CreateSaveFile()
    {
        if (GameSaves == null)
        {
            GameSaves = new List<GameSave>();
        }

        GameSave newSave = new GameSave();
        GameSaves.Add(newSave);
        return newSave;
    }
}


public class Manager_Save : IDisposable
{
    private string _savePath => Path.Combine(Application.dataPath, "SaveData");
    private const string _configFileName = "configs";
    private const string _gameSaveFileName = "saves"; 
    
    private Configs _config;
    
    private GameSaveFiles _saveFiles;

    public Configs Config
    {
        get
        {
            if (_config == null)
            {
                LoadConfig();
            }

            return _config;
        }
    }

    private int _currentSelectIdx;

    public void SaveConfigs()
    {
        Managers.FileManager?.SaveToJson(_savePath, _configFileName, Config);
    }

    public void LoadConfig()
    {
        _config = Managers.FileManager.FileLoadToJson<Configs>(_savePath, _configFileName);

        if (_config == null)
        {
            _config = new Configs();
        }

        int width = Screen.width;
        int height = Screen.height;
        Screen.SetResolution(width, height, Config.FullScreen);
    }

    private void LoadGameSaveFiles()
    {
        _saveFiles = Managers.FileManager.FileLoadToJson<GameSaveFiles>(_savePath, _configFileName);

        if (_saveFiles == null)
        {
            _saveFiles = new GameSaveFiles();
        }
    }
    
    public GameSaveFiles GetSaveFiles()
    {
        if (_saveFiles == null)
        {
            LoadGameSaveFiles();
        }

        return _saveFiles;
    }
    
    public void SelectChange(int idx)
    {
        _currentSelectIdx = idx;
    }
    

    public void ResetConfig()
    {
        _config = new Configs();
        Managers.SoundManager.ResetVolume();
        
        SaveConfigs();
    }

    public void Dispose()
    {
        
    }

}
