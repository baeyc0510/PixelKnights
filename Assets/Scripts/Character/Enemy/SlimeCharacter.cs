/*
 * Class: SlimeCharacter
 * Author: Yuchan Bae
 * Created: 2024년 3월 29일 금요일
 * Description: 슬라임 캐릭터 클래스
 */

using AbilitySystem;
using UI;
using UnityEngine;
using Utils.GameplayTags;

namespace Character
{
    public class SlimeCharacter : EnemyBase
    { 
        public void Jump()
        {
            ASC.ActivateAbility(new AbilitySpec("Jump"));
        }

        public override void TakeDamage(SceneObject sourceObject, float incomingDamage)
        {
            base.TakeDamage(sourceObject, incomingDamage);
            if (incomingDamage > 0)
            {
                GameplayTagContainer container = new GameplayTagContainer();
                container.AddTag(EGameplayTag.Ability_Movement_Move);
                ASC.CancelAbilityByTag(container);
            }
        }
    }
}
