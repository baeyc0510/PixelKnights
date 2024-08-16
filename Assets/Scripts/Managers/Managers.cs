/*
 * Class: Managers
 * Author: Yuchan Bae
 * Created: 2024년 4월 1일 월요일
 * Description: 여러 매니저 인스턴스를 소유하는 전역 매니저 클래스
 */

using Character.Player;
using Controller;
using Stages;
using System;
using UnityEngine;
using Utils.GameplayTags;

public class Managers : MonoBehaviour
{
    public static bool Initialized { get; set; } = false;
    public static bool Destroyed { get; private set; }
    private static Managers _instance;
    public static Managers Instance
    {
        get 
        {

            if (Destroyed) return null;

            Init();
            return _instance;
        }
    }

    private Manager_UI _uiManager = new Manager_UI();
    private Manager_Object _objManager = new Manager_Object();
    private Manager_Asset _assetManager = new Manager_Asset();
    private Manager_File _fileManager = new Manager_File();
    private Manager_Input _inputManager = new Manager_Input();
    private Manager_Save _saveManager = new Manager_Save();
    private Manager_Data _dataManager = new Manager_Data();
    private Manager_Reward _rewardManager = new Manager_Reward();
    private Manager_Gameplay _gameplay = new Manager_Gameplay();
    private GameplayTags _gameplayTagDefs = new GameplayTags();
    private Manager_Sound _soundManager;
    private Manager_Dialogue _dialogueManager = new Manager_Dialogue();
    private Manager_Quest _questManager = new Manager_Quest();


    public static Manager_UI UIManager
    {
        get { return Instance?._uiManager; }
    }

    public static Manager_Object ObjectManager
    {
        get { return Instance?._objManager; }
    }

    public static Manager_Asset AssetManager
    {
        get { return Instance?._assetManager; }
    }

    public static Manager_File FileManager
    {
        get { return Instance?._fileManager; }
    }

    public static Manager_Data DataManager
    {
        get { return Instance?._dataManager; }
    }

    public static Manager_Input InputManager
    {
        get { return Instance?._inputManager; }
    }

    public static Manager_Sound SoundManager
    {
        get { return Instance?._soundManager;}
    }

    public static Manager_Save SaveManager
    {
        get { return Instance?._saveManager; }
    }

    public static Manager_Reward RewardManager
    {
        get { return Instance?._rewardManager; }
    }

    public static Manager_Dialogue DialogueManager
    {
        get { return Instance?._dialogueManager; }
    }
    public static Manager_Gameplay Gameplay
    {
        get { return Instance?._gameplay; }
    }

    public static Manager_Quest QuestManager
    {
        get { return Instance?._questManager; }
    }

    private static void Init()
    {

        Destroyed = false;
        Initialized = true;

        if (_instance == null)
        {
            GameObject go = GameObject.Find("@Managers");
            
            if (go == null)
            {

                go = new GameObject { name = "@Managers" };
                _instance = go.AddComponent<Managers>();
               _instance._soundManager = go.AddComponent<Manager_Sound>();

            }

            DontDestroyOnLoad(go);
            
        }
    }

    public static bool PreLoaded { get; private set; } = false;
    
    public static void PreLoad(Action onLoadComplete = null,Action<string> onStatusChange = null)
    {
        AssetManager.LoadAllAsync<UnityEngine.Object>("PreLoad", (key, count, totalCount) =>
        {
            onStatusChange?.Invoke($"Load Asset {key} ({count} / {totalCount})");
            if (count == totalCount)
            {
                SaveManager.LoadData();
                //QuestManager.Load();
                SoundManager.Init();

                DataManager.LoadAllData(((loaded, current, total) =>
                {
                    onStatusChange?.Invoke($"Load Data {loaded} ({current} / {total})");
                    if (current == total)
                    {
                        PreLoaded = true;
                        onLoadComplete?.Invoke();
                    }
                }));
            }
        });
    }
    
    private void OnDestroy()
    {
        _dataManager.Dispose();
        _saveManager.Dispose();
        _instance = null;

        Destroyed = true;
        Initialized = false;

    }

}