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

[System.Serializable]
public class SaveData
{

    public float MainVolume = 1;
    public float BGMVolume = 1;
    public float SFXVolume = 1;
    public bool FullScreen = true;

}

public class Manager_Save : IDisposable
{

    private string _savePath => Path.Combine(Application.dataPath, "SaveData");
    private string _fileName => "PlayerData";
    private string _inputFileName => "InputData";

    public SaveData Data { get ; private set; }

    public void SaveData()
    {

        Managers.FileManager?.SaveToJson(_savePath, _fileName, Data);

    }

    public void SaveInputData(string value)
    {

        Managers.FileManager.Save(_savePath, _inputFileName, value);

    }

    public void LoadData()
    {

        Data = Managers.FileManager.FileLoadToJson<SaveData>(_savePath, _fileName);

        if(Data == null)
        {

            Data = new();

        }

        int width = Screen.width;
        int height = Screen.height;
        Screen.SetResolution(width, height, Data.FullScreen);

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
