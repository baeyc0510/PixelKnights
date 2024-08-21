/*
 * Class: Ability_Jump
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: 기본 점프 어빌리티
 */

using Sound;
using UnityEngine;

namespace AbilitySystem.Ability
{
    public class Ability_Jump : AbilityBase
    {
        public int MaxJumpCount = 1;
        private int _jumpStack = 0;
        public override void OnGrantedAbility(AbilitySystemComponent ownerASC, AbilitySpec spec, AbilityActivationInfo activationInfo)
        {
            base.OnGrantedAbility(ownerASC, spec, activationInfo);
        }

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
                if (OwnerCharacter.IsGrounded)
                {
                    _jumpStack = 0;
                    return true;
                }
                else if(_jumpStack < MaxJumpCount)
                {
                    return true;
                }

                return false;
            }
        }

        public virtual void Jump()
        {
            if (CanJump)
            {
                Rigidbody2D rb = OwnerCharacter.CharacterRigidbody;
                if (!OwnerCharacter.IsGrounded)
                {
                    rb.velocity = new Vector2(rb.velocity.x, 0.0f);
                }
                rb.AddForce(Vector2.up * OwnerCharacter.JumpForce * rb.mass, ForceMode2D.Impulse);
                
                _jumpStack++;
            }
        }
    }
}