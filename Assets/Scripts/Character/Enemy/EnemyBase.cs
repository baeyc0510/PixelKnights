/*
 * Class: EnemyBase
 * Author: Yuchan Bae
 * Created: 2024년 3월 29일 금요일
 * Description: 모든 적대 캐릭터의 Base 클래스
 */
using Interaction;
using UnityEngine;

namespace Character
{
    public class EnemyBase : CharacterBase, IEnemyInterface
    {
        // 사망시 드랍하는 골드 양
        public int DropGoldAmount = 0;
        
        public int GetDropGold()
        {
            return DropGoldAmount;
        }
        
        public override void TakeDamage(GameObject sourceObject, float incomingDamage)
        {
            if (incomingDamage <= 0)
            {
                return;
            }
            
            CurrentHealth = CurrentHealth - incomingDamage;

            float knockbackDirection = (sourceObject.transform.position.x - transform.position.x) > 0 ? -1f : 1f;
            characterRigidbody.velocity = Vector2.zero;
            characterRigidbody.AddForce(new Vector2(knockbackDirection,1f) *KnockbackForce * characterRigidbody.mass,ForceMode2D.Impulse);

            if(CurrentHealth > 0)
            {
                // Hurt 애니메이션 재생
                CharacterState = ECharacterState.Hurt;
                WaitAndReturnToState(GetAnimationLength("Hurt"), ECharacterState.Idle);
            }
        }
    }
}