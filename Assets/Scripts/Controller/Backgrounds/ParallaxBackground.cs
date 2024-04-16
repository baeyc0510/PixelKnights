/*
 * Class: ParallaxBackground
 * Author: Yuchan Bae
 * Created: 2024년 4월 16일 화요일
 * Description: (Write DESCRIPTION)
 */


using UnityEngine;
namespace Controller.Backgrounds
{
    [System.Serializable]
    public struct ParallaxLayer
    {
        public Transform layer; // 배경 레이어의 Transform
        public float speed;     // 해당 레이어의 움직임 속도
    }
    
    public class ParallaxBackground : MonoBehaviour
    {
        public ParallaxLayer[] layers;
        private Vector3 previousCamPos; // 이전 프레임의 카메라 위치

        void Start()
        {
            // 카메라의 초기 위치
            previousCamPos = Camera.main.transform.position;
        }

        void Update()
        {
            foreach (ParallaxLayer layer in layers)
            {
                float parallaxX = (previousCamPos.x - Camera.main.transform.position.x) * layer.speed;
                Vector3 newLayerPosition = layer.layer.position;
                newLayerPosition.x += parallaxX;
                layer.layer.position = newLayerPosition;
            }

            // previousCamPos 업데이트
            previousCamPos = Camera.main.transform.position;
        }
    }
}