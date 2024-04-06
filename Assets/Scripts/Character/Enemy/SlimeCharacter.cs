/*
 * Class: SlimeCharacter
 * Author: Yuchan Bae
 * Created: 2024년 3월 29일 금요일
 * Description: 슬라임 캐릭터 클래스
 */
using UI;
using UnityEngine;

namespace Character
{
    public class SlimeCharacter : EnemyBase
    {
        public override ECharacterState CharacterState 
        {  
            get
            {
                return base.CharacterState;
            }
            set
            {
                if (value == ECharacterState.Jump)
                {
                    base.CharacterState = ECharacterState.Idle;
                    return;
                }
                // 피격 애니메이션 중에는 움직임 비활성화
                if (value == ECharacterState.Hurt)
                {
                    CanMove = false;
                }
                else
                {
                    CanMove = true;
                }

                base.CharacterState = value;
            }
            
        }
        public override void PlayAttack()
        {
            base.PlayAttack();
        }
        public override void Attack()
        {
            // 공격 판정
            string targetTag = gameObject.CompareTag("Player") ? "Enemy" : "Player";
            Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position + ForwardDirection*new Vector3(0.5f, 0, 0), AttackRange / 2,_creatureLayer);

            foreach (var enemy in hitEnemies)
            {
                if (enemy == null)
                {
                    return;
                }
                
                if (enemy.gameObject.CompareTag(targetTag))
                {
                    CharacterBase enemyCharacter = enemy.gameObject.GetComponent<CharacterBase>();
                    
                    if (enemyCharacter == null)
                    {
                        continue;
                    }
                    
                    enemyCharacter.TakeDamage(gameObject, AttackPower);
                   
                    GameObject floatingText = Instantiate(FloatingTextPrefab,  enemy.gameObject.transform.position + new Vector3(0,0.5f,0), Quaternion.identity);
                    floatingText.GetComponent<UI_FloatingText>().SetTextAndPlay(AttackPower.ToString());
                }
            }
        }

        public override void Jump()
        {
            if (CanJump)
            {
                characterRigidbody.AddForce(Vector2.up*JumpForce*characterRigidbody.mass,ForceMode2D.Impulse);
                isJumping = true;
            }
        }

        protected override void OnCollisionExit2D(Collision2D other)
        {
            return;
        }
    }
}
