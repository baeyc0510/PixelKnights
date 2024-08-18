/*
 * Class: CameraEvent
 * Author: Yuchan Bae
 * Created: 2024년 5월 22일 수요일
 * Description: 카메라 흔들림을 발생시키는 이벤트
 */

using Cinemachine;
using Controller;
using UnityEngine;

namespace CustomEvents
{
    [CreateAssetMenu(fileName = "CameraShakeEvent", menuName = "Events/Camera/CameraShake")]
    public class CameraShakeEvent : CustomEvent
    {
        public NoiseSettings NoiseSetting; 
        public float CameraShakeDuration = 0.0f;
        public float CameraShakeIntensity = 0.0f;
        public float CameraShakeFrequency = 1.0f;

        public override void TriggerEvent(GameObject instigator = null)
        {
            base.TriggerEvent();

            CameraController controller = Managers.Gameplay.GetCameraController();
            if (controller != null)
            {
                controller.ShakeCamera(NoiseSetting, CameraShakeDuration,CameraShakeIntensity,CameraShakeFrequency);
            }
        }
    }
}