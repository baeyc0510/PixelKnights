/*
 * Class: ParallaxBackground
 * Author: Yuchan Bae
 * Created: 2024년 4월 16일 화요일
 * Description: 움직이는 배경효과를 발생시키는 컴포넌트
 */


using Stages;
using UnityEngine;
namespace Controller.Backgrounds
{
    [System.Serializable]
    public struct ParallaxLayer
    {
        public Transform BackgroundLayer; // 배경 레이어의 Transform
        public float MovingSpeed;     // 해당 레이어의 움직임 속도
    }
    
    public class ParallaxBackground : MonoBehaviour
    {
        public ParallaxLayer[] Layers;
        private Vector3 _previousCamPos; // 이전 프레임의 카메라 위치
        private CameraController _cameraController;
        private StageBase _ownerStage;
        
        void Start()
        {
            _cameraController = Camera.main.gameObject.GetComponent<CameraController>();
            _ownerStage = GetComponentInParent<StageBase>();
            
            // 카메라의 초기 위치
            _previousCamPos = Camera.main.transform.position;
        }

        void Update()
        {

            return; //나중에 없애기

            if (_cameraController.FocusedStage == _ownerStage)
            {
                UpdateBackgroundPosition();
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

            // previousCamPos 업데이트
            _previousCamPos = Camera.main.transform.position;
        }
    }
}