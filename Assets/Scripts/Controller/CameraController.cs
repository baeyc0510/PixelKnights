/*
 * Class: CameraController
 * Author: Yuchan Bae
 * Created: 오후 6:40:04
 * Description: (Write DESCRIPTION)
 */

using Cinemachine;
using Stages;
using System;
using UnityEngine;
using Utils;
namespace Controller
{
    public class CameraController : MonoBehaviour
    {
        public CinemachineVirtualCamera virtualCamera;
        private CinemachineConfiner2D _cameraConfiner;
        public StageBase FocusedStage {get; private set;}

        private void Awake()
        {
            _cameraConfiner = virtualCamera.gameObject.AddOrGetComponent<CinemachineConfiner2D>();
        }

        public void FocusStage(StageBase target)
        {
            FocusedStage = target;
            _cameraConfiner.m_BoundingShape2D = FocusedStage.CameraConfinerShape;
        }
    }
}