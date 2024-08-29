/*
 * Class: SlimeCharacter
 * Author: Yuchan Bae
 * Created: 2024년 3월 29일 금요일
 * Description: 슬라임 캐릭터 클래스
 */

using CustomEvents;
using GameplayTagSystem;

namespace Character.Enemy
{
    public class SlimeCharacter : EnemyBase
    { 
        public void Jump()
        {
            ASC.TryActivateAbilityByTag(GameplayTags.Ability_Movement_Jump);
        }

        public override void TakeDamage(DamageResult damageResult, SceneObject sourceObject, float incomingDamage, float knockbackForce)
        {
            base.TakeDamage(damageResult,sourceObject, incomingDamage,knockbackForce);
            if (incomingDamage > 0)
            {
                ASC.CancelAbilityByTag(GameplayTags.Ability_Movement_Move);
            }
        }
    }
}
