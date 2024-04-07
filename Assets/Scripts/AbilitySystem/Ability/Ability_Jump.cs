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
            Jump();
            EndAbility();
        }
        
        // 기본 점프 함수
        public virtual bool CanJump
        {
            get
            {
                return OwnerCharacter.IsGrounded;
            }
        }
        public virtual void Jump()
        {
            if (CanJump)
            {
                Rigidbody2D rb = OwnerCharacter.CharacterRigidbody;
                rb.AddForce(Vector2.up * OwnerCharacter.JumpForce * rb.mass, ForceMode2D.Impulse);
            }
        }
    }
}