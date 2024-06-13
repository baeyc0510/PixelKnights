/*
 * Class: GameState
 * Author: Yuchan Bae
 * Created: 2024년 5월 12일 일요일
 * Description: (Write DESCRIPTION)
 */

using Character.Player;
using Controller;
using Stages;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Utils;
using Debug = System.Diagnostics.Debug;

public class Manager_Gameplay
{
    private PlayerBase _player;
    private PlayerController _playerController;
    private StageBase _currentStage;
    private CameraController _cameraController;
    private List<StageBase> _stages = new List<StageBase>();
    
    public event Action<int> OnStageChange;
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

    public void ChangeStage(StageBase newStage, Vector3 targetPos)
    {

        if (newStage == null)
        {
            return;
        }
        
        newStage.gameObject.SetActive(true);


        if (_currentStage != newStage)
        {
            if (_currentStage != null)
            {
                _currentStage.gameObject.SetActive(false);
            }

            OnStageChange?.Invoke(newStage.StageId);

            if(targetPos != Vector3.zero)
            {

                Managers.SaveManager.PlayerSaveData.CurrentStage = newStage.StageId;
                Managers.SaveManager.PlayerSaveData.PlayerPos = targetPos;

            }


            _currentStage = newStage;
            GetCameraController()?.FocusStage(newStage);
            _currentStage.OnStageEnable();
        }
    }

    public List<StageBase> GetStages()
    {
        _stages.Clear();

        //씬 다시 로딩시 에러
        if (_stages.Count == 0)
        {
            GameObject root = GameObject.Find("Stage");
            if (root != null)
            {
                _stages.AddRange(root.GetComponentsInChildren<StageBase>());
            }
        }
        
        return _stages;
    }

    public Coroutine StartCorutione(IEnumerator coroutine, MonoBehaviour owner = null)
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

    public Coroutine StartCorutione(IEnumerator coroutine, GameObject owner)
    {

        var handle = owner.AddOrGetComponent<CorutineHandle>();
        return handle.StartCoroutine(coroutine);

    }

}
