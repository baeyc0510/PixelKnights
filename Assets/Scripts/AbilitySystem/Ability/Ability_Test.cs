using UnityEngine;
using VFX;

namespace AbilitySystem.Ability
{
    public class Ability_Test : AbilityBase
    {
        public GameObject TestVFX;
        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
            Debug.Log("Test Ability Activated");
            VFXComponent vfx = GameplayLibrary.SpawnVFX(TestVFX, OwnerCharacter.transform);
            vfx.Activate(true);
        }
    }
}