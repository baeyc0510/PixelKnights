/*
 * Class: Portal
 * Author: Yuchan Bae
 * Created: 오후 5:57:23
 * Description: (Write DESCRIPTION)
 */

using AbilitySystem;
using AbilitySystem.Ability;
using Character.Player;
using Controller;
using Interaction;
using Sound;
using Stages;
using UnityEngine;
using Utils;

namespace Props
{
    public class Portal : PropBase, IInteractable
    {
        public StageBase OwnerStage { get; private set; }
        public GameObject TargetPortal;
        public AudioClip PlayClip;

        protected override void Awake()
        {
            base.Awake();
            OwnerStage = GetComponentInParent<StageBase>();
        }

        public void Interact(SceneObject target)
        {
            if (TargetPortal == null || !TargetPortal.TryGetComponent<Portal>(out Portal targetPortal))
            {
                GameplayLibrary.EndInteraction(target);
                return;
            }

            Managers.SoundManager.PlaySound(PlayClip, ESoundType.SFX);

            if (target is PlayerBase player)
            {
                StageBase targetStage = targetPortal.OwnerStage;
                Managers.Gameplay.ChangeStage(targetStage, TargetPortal.transform.position + 0.5f * Vector3.up);
                if (Camera.main.gameObject.TryGetComponent<CameraController>(out CameraController cameraController))
                {
                    player.CharacterRigidbody.velocity = Vector2.zero;
                    player.transform.position = TargetPortal.transform.position + 0.5f * Vector3.up;

                    cameraController.FocusStage(targetStage);
                }
            }

            GameplayLibrary.EndInteraction(target);
        }
    }
}