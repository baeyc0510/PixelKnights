/*
 * Class: CameraController
 * Author: Yuchan Bae
 * Created: 오후 6:40:04
 * Description: Virtual Camera의 위치와 Confiner를 설정
 */

using Cinemachine;
using Stages;
using UnityEngine;
using Utils;
namespace Controller
{
    public class CameraController : MonoBehaviour
    {
        public CinemachineVirtualCamera virtualCamera;
        public CinemachineConfiner2D _cameraConfiner;
        public StageBase FocusedStage;

        private void Awake()
        {
            _cameraConfiner = virtualCamera.gameObject.AddOrGetComponent<CinemachineConfiner2D>();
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
            float cameraHeight = 2f * virtualCamera.m_Lens.OrthographicSize;
            float cameraWidth = cameraHeight * virtualCamera.m_Lens.Aspect;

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
            
            virtualCamera.PreviousStateIsValid = false;  // 이전 상태 무효화
            virtualCamera.UpdateCameraState(Vector3.up, Time.deltaTime);  // 강제 상태 업데이트
            
            virtualCamera.transform.position = newPosition;  // 새 위치로 카메라 위치 설정
            
            virtualCamera.OnTargetObjectWarped(virtualCamera.Follow,newPosition - cameraPosition);

        }
    }
}