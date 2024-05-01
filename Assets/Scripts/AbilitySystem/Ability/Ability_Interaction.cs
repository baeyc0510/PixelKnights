/*
* Class: Ability_Interaction
* Author: 최대원
* Created: 2024년 4월 19일 금요일
* Description: 플레이어 상호작용 어빌리티
*/

using AbilitySystem.Ability;
using Event;
using Interaction;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Utils;

namespace AbilitySystem.Ability
{

    public class Ability_Interaction : AbilityBase
    {
        protected override void OnActivateAbility()
        {

            base.OnActivateAbility();

            WaitEvent(EEventNames.EndInteraction, (evt) =>
            {
                Debug.Log("Event Received");
                EndAbility();
            });
            
            Transform characterTransform = OwnerCharacter.transform;
            Collider2D interactableObject = Physics2D.OverlapBox(characterTransform.position, characterTransform.localScale, 0, GameplayLibrary.InteractionLayer);

            if(interactableObject != null)
            {

                if(interactableObject.TryGetComponent<IInteractable>(out var interaction))
                {
                    interaction.Interact(OwnerCharacter);
                }
            }
        }

    }

}