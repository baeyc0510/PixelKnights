/*
 * Class: Ability_Attack
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: (Write DESCRIPTION)
 */

using AbilitySystem.Ability;
using Character;
using UI;
using UnityEngine;
using Utils;

namespace AbilitySystem
{
    public class Ability_Attack : AbilityBase
    {
        protected override void OnActivateAbility()
        {
                OwnerCharacter.PlayAnimation("Attack1");
            WaitEvent("Attack",(@event => { Attack();} ));
            
            this.WaitSeconds(OwnerCharacter.GetAnimationLength("Attack1"), (() =>
            {
                EndAbility();
            }));
        }

        protected virtual void Attack()
        {
            float AttackRange = OwnerCharacter.AttackRange;
            float AttackPower = OwnerCharacter.AttackPower;
            
            // 공격 판정
            string targetTag = OwnerCharacter.gameObject.CompareTag("Player") ? "Enemy" : "Player";
            
            Collider2D[] hitEnemies = Physics2D.OverlapCircleAll( OwnerCharacter.transform.position + OwnerCharacter.ForwardDirection*new Vector3(0.5f, 0, 0), AttackRange / 2,Managers.CreatureLayer);

            foreach (var enemy in hitEnemies)
            {
                if (enemy.gameObject.CompareTag(targetTag))
                {
                    enemy.gameObject.GetComponent<CharacterBase>()?.TakeDamage(OwnerCharacter, AttackPower);
                }
            }
        }
    }
}