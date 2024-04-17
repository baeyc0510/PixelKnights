using UnityEngine;
using VFX;

namespace AbilitySystem.Ability
{
    /*
     * 테스트용 어빌리티
     */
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