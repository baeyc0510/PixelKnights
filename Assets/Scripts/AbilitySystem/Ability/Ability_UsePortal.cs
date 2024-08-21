/*
 * Class: Ability_UsePortal
 * Author: Yuchan Bae
 * Created: 2024년 8월 21일 수요일
 * Description: (Write DESCRIPTION)
 */

using Controller;
using Props;
using Sound;
using Stages;
using UnityEngine;
using Utils;

namespace AbilitySystem.Ability
{
    public class Ability_UsePortal : AbilityBase
    {
        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
            
            Transform characterTransform = OwnerCharacter.transform;
            // 특정 위치를 중심으로 상호작용 반경 내의 모든 콜라이더를 검색
            Collider2D[] colliders = Physics2D.OverlapCircleAll(characterTransform.position, 0.5f, GameplayLibrary.InteractionLayer);

            bool foundInteractable = false;
            
            foreach (Collider2D collider in colliders)
            {
                if (collider.TryGetComponent<Portal>(out var portal))
                {
                    Managers.SoundManager.PlaySound(ESoundName.EVT_Teleport);
                    StageBase targetStage = portal.TargetPortal.OwnerStage;
                    Managers.Gameplay.ChangeStage(targetStage);
                    
                    if (Camera.main.gameObject.TryGetComponent(out CameraController cameraController))
                    {
                        OwnerCharacter.CharacterRigidbody.velocity = Vector2.zero;
                        OwnerCharacter.transform.position = portal.TargetPortal.transform.position + 0.5f * Vector3.up;

                        cameraController.FocusStage(targetStage);
                    }
                    break;
                }
            }
            
            EndAbility();
        }
    }
}