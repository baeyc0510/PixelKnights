/*
* Class: Ability_Interaction
* Author: 최대원
* Created: 2024년 4월 19일 금요일
* Description: 플레이어 상호작용 어빌리티
*/

using AbilitySystem.Ability;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AbilitySystem.Ability
{

    public class Ability_Interaction : AbilityBase
    {

        protected override void OnActivateAbility()
        {

            base.OnActivateAbility();

            var interactonObject = Physics2D.OverlapBox(OwnerASC.transform.position, OwnerASC.transform.localScale, 0, GameplayLibrary.InteractionLayer);

            if(interactonObject != null)
            {

                if(interactonObject.TryGetComponent<IInteratcionAble>(out var interatcion))
                {

                    interatcion.Interaction(this);

                }

            }

        }

    }

}