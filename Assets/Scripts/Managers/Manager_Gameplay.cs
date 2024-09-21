/*
 * Class: Manager_Gameplay
 * Author: Yuchan Bae
 * Created: 2024년 5월 12일 일요일
 * Description: 플레이어,카메라,스테이지 정보 저장 및 스테이지 전환 관리
 */

using Character.Player;
using Controller;
using Stages;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class SaveBase
{
    public bool IsDirty { get; private set; }
    public SaveBase()
    {
        IsDirty = false;
    }

    public void SetDirty()
    {
        IsDirty = true;
    }

    public bool IsGameObjectEnabled = false;
    public bool HasDestroyed = false;
}
public class GameState
{
    private Dictionary<string, SaveBase> _states = new Dictionary<string, SaveBase>();
    public int StageId { get; private set; }
    public string StageName { get; private set; }

    public void SetStage(StageBase stage)
    {
        if (stage != null)
        {
            StageId = stage.StageId;
            StageName = stage.StageName;    
        }
    }
    
    public void OverrideState(GameObject go, int id, SaveBase state)
    {
        if (go == null)
        {
            Debug.Log("Save Failed : GameObject is null");
            return;
        }

        if (state == null)
        {
            Debug.Log("Save Failed : State is None");
            return;
        }

        state.SetDirty();
        string hash = GenerateHash(go, id);
        _states[hash] = state;
    }

    public T LoadState<T>(GameObject go, int id) where T : SaveBase, new()
    {
        string hash = GenerateHash(go, id);
        
         if (_states.TryGetValue(hash, out SaveBase existingState))
        {
            T castedState = existingState as T;

            if (castedState != null)
            {
                return castedState;
            }
        }
        
        T newState = new T();
        _states[hash] = newState;
        return newState;
    }

    private string GenerateHash(GameObject go, int id)
    {
        if (go == null)
        {
            return String.Empty;
        }
        
        // 현재 게임 오브젝트의 이름
        string objectName = go.name;
        // 부모 오브젝트가 있는 경우 부모 이름, 없으면 빈 문자열
        string parentName = go.transform.parent != null ? go.transform.parent.name : "";
        // 해시 값을 생성할 문자열 조합
        string input = id + objectName + parentName;
        // 해시 값 생성
        string hash = ComputeHash(input);

        return hash;
    }
    private string ComputeHash(string input)
    {
        using (SHA256 sha256Hash = SHA256.Create())
        {
            byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(input));
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                builder.Append(bytes[i].ToString("x2"));
            }
            return builder.ToString();
        }
    }
}
public class Manager_Gameplay
{
    private GameState _gameState = new GameState();
    
    private PlayerBase _player;
    private PlayerController _playerController;
    private StageBase _currentStage;
    private CameraController _cameraController;
    private List<StageBase> _stages = new List<StageBase>();
    private PlayableDirector _director;
    public event Action<int> OnStageChange;

    public void SetGameState(GameState gameState)
    {
        //TODO: 구현, 플레이어 위치 조정, stage 활성화 / 비활성화 조정 등
    }

    public GameState GetGameState() { return _gameState;}
    
    public PlayerBase GetPlayer()
    {
        if (_player == null)
        {
            GameObject go = GameObject.FindWithTag("Player");
            _player = go.GetComponent<PlayerBase>();
            _playerController = go.GetComponent<PlayerController>();
        }
        return _player;   
    }

    public SceneBase GetCurrentScene()
    {

        return UnityEngine.Object.FindObjectOfType<SceneBase>();

    }

    public void SetPlayer(PlayerController inController)
    {
        _playerController = inController;
        _player = inController.PlayerCharacter;
    }

    public PlayerController GetPlayerController()
    {
        if (_playerController == null)
        {
            GameObject go = GameObject.FindWithTag("Player");
            _player = go.GetComponent<PlayerBase>();
            _playerController = go.GetComponent<PlayerController>();
        }
        return _playerController;
    }

    public StageBase GetCurrentStage()
    {
        if (_currentStage == null)
        {
            _currentStage = _stages[0];
            _gameState.SetStage(_currentStage);
        }
        return _currentStage;
    }

    public CameraController GetCameraController()
    {
        if (_cameraController == null)
        {
            Debug.Assert(Camera.main != null, "Camera.main != null");
            _cameraController = Camera.main.GetComponent<CameraController>();
        }
        return _cameraController;
    }

    public void RegisterStage(StageBase stage)
    {
        if (stage != null)
        {
            _stages.Add(stage);
        }
    }

    public void ChangeStage(int stageId)
    {
        StageBase targetStage = null;
        foreach (StageBase stage in GetStages())
        {
            if (stage.StageId == stageId)
            {
                targetStage = stage;
                break;
            }
        }
        
        ChangeStage(targetStage);
    }
    
    public void ChangeStage(StageBase newStage)
    {
        if (newStage == null)
        {
            return;
        }
        
        newStage.gameObject.SetActive(true);
        
        if (_currentStage != newStage)
        {
            foreach (StageBase stage in _stages)
            {
                if (stage != null && stage != newStage)
                {
                    stage.gameObject.SetActive(false);
                }
            }

            OnStageChange?.Invoke(newStage.StageId);

            _currentStage = newStage;
            GetCameraController()?.FocusStage(newStage);
            _currentStage.OnStageEnable();
        }
        _gameState.SetStage(_currentStage);
    }

    public List<StageBase> GetStages()
    {
        if (_stages.Count == 0)
        {
            GameObject root = GameObject.Find("Stage");
            if (root != null)
            {
                _stages.AddRange(root.GetComponentsInChildren<StageBase>(true));
            }
        }
        
        return _stages;
    }

    public Coroutine StartCoroutine(IEnumerator coroutine, MonoBehaviour owner = null)
    {
        if (owner != null)
        {
            return owner.StartCoroutine(coroutine);
        }
        else
        {
            return Managers.Instance.StartCoroutine(coroutine);
        }
    }

    public void SetDirector(PlayableDirector director)
    {
        _director = director;
    }

    public PlayableDirector GetDirector()
    {
        return _director;
    }

    public void PlayTimeline(TimelineAsset timelineAsset)
    {
        if (_director != null)
        {
            _director.playableAsset = timelineAsset;
            foreach (var track in timelineAsset.GetOutputTracks())
            {
                var binding = _director.GetGenericBinding(track);
                _director.SetGenericBinding(track, binding);
            }
            _director.Play();
        }
    }
    

}
