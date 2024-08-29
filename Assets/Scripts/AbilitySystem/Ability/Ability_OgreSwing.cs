/*
 * Class: Ability_OgreSwing
 * Author: Yuchan Bae
 * Created: 2024년 8월 21일 수요일
 * Description: (Write DESCRIPTION)
 */

using Character;
using CustomEvents;
using UnityEngine;

namespace AbilitySystem.Ability
{
    public class Ability_OgreSwing : Ability_EnemyAttack
    {
        [SerializeField] private float _swingForce = 5.0f;
        
        protected override DamageResult Attack()
        {
            var result = base.Attack();

            foreach (var damagedObject in result.DamagedObjects)
            {
                if (damagedObject is CharacterBase damagedCharacter)
                {
                    var rb = damagedCharacter.CharacterRigidbody;
                    float dirX = damagedCharacter.transform.position.x > OwnerCharacter.transform.position.x ? 1.0f : -1.0f;
                    Vector2 direction = new Vector2(dirX, 1.0f);
                    direction.Normalize();
                    rb.AddForce(direction * _swingForce * rb.mass, ForceMode2D.Impulse);
                }
            }
            
            return result;
        }

        protected override void OnEndAbility()
        {
            base.OnEndAbility();
        }
    }
}