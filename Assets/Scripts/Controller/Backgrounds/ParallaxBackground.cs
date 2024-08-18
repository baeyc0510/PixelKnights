/*
 * Class: ParallaxBackground
 * Author: Yuchan Bae
 * Created: 2024년 4월 16일 화요일
 * Description: 움직이는 배경효과를 발생시키는 컴포넌트
 */


using Stages;
using System.Collections;
using UnityEngine;
namespace Controller.Backgrounds
{
    [System.Serializable]
    public struct ParallaxLayer
    {
        public Transform BackgroundLayer; // 배경 레이어의 Transform
        public float MovingSpeed;     // 해당 레이어의 움직임 속도
    }
    
    public class ParallaxBackground : InitBase
    {
        public ParallaxLayer[] Layers;
        private Vector3 _previousCamPos; // 이전 프레임의 카메라 위치
        private CameraController _cameraController;
        private StageBase _ownerStage;

        private float _prevTargetX;
        
        
        protected override void Start()
        {
            base.Start();

            
            // 카메라의 초기 위치

        }

        protected override void OnEnable()
        {
            base.OnEnable();
            StartCoroutine("Co");
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            StopCoroutine("Co");
        }

        private IEnumerator Co()
        {

            yield return new WaitForSeconds(1);
            _cameraController = Camera.main.gameObject.GetComponent<CameraController>();
            _ownerStage = GetComponentInParent<StageBase>();
            _previousCamPos = Camera.main.transform.position;
            _prevTargetX = _cameraController.VirtualCamera.Follow.position.x;

            while (true)
            {

                yield return null;
                Updating();

            }

        }

        void Updating()
        {
            if (_cameraController != null && _cameraController.FocusedStage == _ownerStage)
            {
                Transform target = _cameraController.VirtualCamera.Follow;
                if (target != null)
                {
                    float deltaX = target.position.x - _prevTargetX;

                    if (Mathf.Abs(deltaX) > 0.01f) // 이동이 발생한 경우에만 배경 이동
                    {
                        UpdateBackgroundPosition();
                    }

                    _prevTargetX = target.position.x;
                    // previousCamPos 업데이트
                    _previousCamPos = Camera.main.transform.position;
                }
            }
        }

        void UpdateBackgroundPosition()
        {
            foreach (ParallaxLayer layer in Layers)
            {
                float parallaxX = (_previousCamPos.x - Camera.main.transform.position.x) * layer.MovingSpeed;
                Vector3 newLayerPosition = layer.BackgroundLayer.position;
                newLayerPosition.x += parallaxX;
                layer.BackgroundLayer.position = newLayerPosition;
            }
        }
    }
}