

using UnityEngine;

namespace AbilitySystem.Ability
{
    public class Ability_Dash : AbilityBase
    {
        public float DashDistance = 5.0f;
        
        private float _direction = 0.0f;
        private float _velocity = 0.0f;

        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
            
            OwnerCharacter.PlayAnimation("Dash");
            EndAbilityOnAnimationEnded("Dash");

            _direction = OwnerCharacter.ForwardDirection;
            Vector2 velocity = OwnerCharacter.CharacterRigidbody.velocity;
            OwnerCharacter.CharacterRigidbody.velocity = new Vector2(0.0f, velocity.y);

            float animLength = OwnerCharacter.GetAnimationLength("Dash");
            if (animLength > 0.0f)
            {
                _velocity = DashDistance / animLength;
            }
            
            Debug.Log("Dash");
        }

        protected override void UpdateAbility()
        {
            base.UpdateAbility();
            
            Vector2 velocity = OwnerCharacter.CharacterRigidbody.velocity;
            OwnerCharacter.CharacterRigidbody.velocity = new Vector2(_velocity * Time.deltaTime, velocity.y);
        }
    }
}