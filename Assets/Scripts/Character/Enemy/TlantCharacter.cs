/*
 * Class: TlantCharacter
 * Author: Yuchan Bae
 * Created: 2024년 6월 1일 토요일
 * Description: (Write DESCRIPTION)
 */

using CustomEvents;
using UnityEngine;

namespace Character.Enemy
{
    public class TlantCharacter : EnemyBase
    {
        public override void TakeDamage(HitResult hitResult, SceneObject sourceObject, float incomingDamage, float knockbackForce = 0)
        {
            base.TakeDamage(hitResult, sourceObject, incomingDamage, 0.0f);
        }

        public override void PlayAnimation(string animationName)
        {
            base.PlayAnimation(animationName);
            Debug.Log(animationName);
        }
    }
}