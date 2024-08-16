/*
* Class: Ability_Interaction
* Author: 최대원
* Created: 2024년 4월 19일 금요일
* Description: 플레이어 상호작용 어빌리티
*/

using AbilitySystem.Ability;
using CustomEvents;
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
            
            Transform characterTransform = OwnerCharacter.transform;
            // 특정 위치를 중심으로 상호작용 반경 내의 모든 콜라이더를 검색
            Collider2D[] colliders = Physics2D.OverlapCircleAll(characterTransform.position, 3.0f, GameplayLibrary.InteractionLayer);

            bool foundInteractable = false;
            
            foreach (Collider2D collider in colliders)
            {
                // 오브젝트가 IInteractable 인터페이스를 구현하고 있는지 확인
                if (collider.TryGetComponent<IInteractable>(out var interaction))
                {
                    foundInteractable = true;
                    
                    WaitEvent(EEventNames.EndInteraction, (evt) =>
                    {
                        EndAbility();
                    });
                    interaction.Interact(OwnerCharacter);
                    break;
                }
            }

            if (!foundInteractable)
            {
                EndAbility();
            }
        }

    }

}