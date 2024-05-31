/*
 * Class: CameraController
 * Author: Yuchan Bae
 * Created: 오후 6:40:04
 * Description: Virtual Camera의 움직임 조정
 */

using Cinemachine;
using Stages;
using System.Collections;
using UnityEngine;
using Utils;
namespace Controller
{
    public class CameraController : MonoBehaviour
    {
        public CinemachineVirtualCamera VirtualCamera;
        public CinemachineConfiner2D _cameraConfiner;
        public StageBase FocusedStage;

        private CinemachineBasicMultiChannelPerlin _noise;
        private Coroutine _shakeCameraTask = null;
        private void Awake()
        {
            _cameraConfiner = VirtualCamera.gameObject.AddOrGetComponent<CinemachineConfiner2D>();
            _noise = VirtualCamera.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
            if (_noise == null)
            {
                _noise = VirtualCamera.AddCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
            }
        }

        private void Start()
        {
            if (FocusedStage != null)
            {
                FocusStage(FocusedStage);
            }
        }

        
        public void FocusStage(StageBase target)
        {
            if (target == null)
            {
                return;
            }
            
            FocusedStage = target;
            _cameraConfiner.InvalidateCache();
            _cameraConfiner.m_BoundingShape2D = FocusedStage.CameraConfinerShape;
            Collider2D confinerBounds = _cameraConfiner.m_BoundingShape2D;
            
            // 카메라의 화면 너비를 계산
            float cameraHeight = 2f * VirtualCamera.m_Lens.OrthographicSize;
            float cameraWidth = cameraHeight * VirtualCamera.m_Lens.Aspect;

            // 카메라의 현재 위치
            Vector3 cameraPosition = virtualCamera.transform.position;
            Vector3 newPosition = cameraPosition;
            
            //경계를 벗어난 경우 조정
            if (cameraWidth > confinerBounds.bounds.size.x)
            {
                newPosition.x = confinerBounds.bounds.center.x;
            }
            else
            {
                if (cameraPosition.x - cameraWidth / 2 < confinerBounds.bounds.min.x)
                {
                    newPosition.x = confinerBounds.bounds.min.x + cameraWidth / 2;
                }
                else if (cameraPosition.x + cameraWidth / 2 > confinerBounds.bounds.max.x)
                {
                    newPosition.x = confinerBounds.bounds.max.x - cameraWidth / 2;
                }
            }
            
            VirtualCamera.PreviousStateIsValid = false;  // 이전 상태 무효화
            VirtualCamera.UpdateCameraState(Vector3.up, Time.deltaTime);  // 강제 상태 업데이트
            
            virtualCamera.transform.position = newPosition;  // 새 위치로 카메라 위치 설정
            
            virtualCamera.OnTargetObjectWarped(virtualCamera.Follow,newPosition - cameraPosition);

        }

        public void ShakeCamera(NoiseSettings noiseSettings,float duration, float intensity, float frequency)
        {

            if (_shakeCameraTask != null)
            {
                StopCoroutine(_shakeCameraTask);
            }

            _shakeCameraTask = StartCoroutine(CoShakeCamera(noiseSettings,duration,intensity,frequency));
        }
        
        private IEnumerator CoShakeCamera(NoiseSettings noiseSettings, float duration, float intensity,float frequency)
        {
            float elapsed = 0.0f;

            NoiseSettings cachedProfile = _noise.m_NoiseProfile;
            
            if (noiseSettings != null)
            {
                _noise.m_NoiseProfile = noiseSettings;    
            }
            _noise.m_AmplitudeGain = intensity;
            _noise.m_FrequencyGain = frequency;

            while (elapsed < duration)
            {
                Debug.Log("Shake");
                elapsed += Time.deltaTime;
                yield return null;
            }

            // 흔들림이 끝나면 Noise 값 초기화
            _noise.m_NoiseProfile = cachedProfile;
            _noise.m_AmplitudeGain = 0f;
            _noise.m_FrequencyGain = 0f;
            
            _shakeCameraTask = null;
            
        }
        
    }
}