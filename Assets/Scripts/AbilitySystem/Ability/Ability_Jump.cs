/*
 * Class: Ability_Jump
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: 기본 점프 어빌리티
 */

using AbilitySystem.Ability;
using UnityEngine;

namespace AbilitySystem
{
    public class Ability_Jump : AbilityBase
    {
        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
            OwnerCharacter.Jump();
            EndAbility();
        }

        protected override void OnEndAbility()
        {
            base.OnEndAbility();
            Debug.Log("End Jump");
        }
    }
}