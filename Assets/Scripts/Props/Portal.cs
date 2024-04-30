/*
 * Class: Portal
 * Author: Yuchan Bae
 * Created: 오후 5:57:23
 * Description: (Write DESCRIPTION)
 */

using AbilitySystem.Ability;
using Character.Player;
using Controller;
using Interaction;
using Stages;
using UnityEngine;

namespace Props
{
    public class Portal : PropBase, IInteractable
    {
        public StageBase OwnerStage { get; private set; }
        public GameObject TargetPortal;

        protected override void Awake()
        {
            base.Awake();
            OwnerStage = GetComponentInParent<StageBase>();
        }

        public void Interact(SceneObject target, AbilityBase ability)
        {
            if (TargetPortal == null || !TargetPortal.TryGetComponent<Portal>(out Portal targetPortal))
            {
                ability.EndAbility();
                return;
            }

            if (target is PlayerBase player)
            {
                StageBase targetStage = targetPortal.OwnerStage;
                if (Camera.main.gameObject.TryGetComponent<CameraController>(out CameraController cameraController))
                {
                    cameraController.FocusStage(targetStage);
                    player.CharacterRigidbody.velocity = Vector2.zero;
                    player.transform.position = TargetPortal.transform.position + 0.5f * Vector3.up;
                }
            }

            ability.EndAbility();

        }
    }
}