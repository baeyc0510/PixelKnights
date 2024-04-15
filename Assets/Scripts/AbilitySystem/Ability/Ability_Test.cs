using UnityEngine;

namespace AbilitySystem.Ability
{
    public class Ability_Test : AbilityBase
    {
        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
            Debug.Log("Test Ability Activated");
        }
    }
}