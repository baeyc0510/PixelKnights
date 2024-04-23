using UnityEngine;
using Utils;
using VFX;

namespace AbilitySystem.Ability
{
    /*
     * 테스트용 어빌리티
     */
    public class Ability_Test : AbilityBase
    {
        public GameObject TestVFX;
        public bool AttachToCharacter = false;
        public bool FlipToForwardDirection = false;
        public Vector3 SpawnOffset = new Vector3(0.0f,0.0f,0.0f);
        
        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
            Debug.Log("Test Ability Activated");
            if (AttachToCharacter)
            {
                VFXComponent vfx = GameplayLibrary.SpawnVFX(TestVFX, OwnerCharacter.transform);
                
                if (FlipToForwardDirection)
                {
                    vfx.gameObject.GetComponent<SpriteRenderer>().flipX = OwnerCharacter.ForwardDirection < 0;
                }

                vfx.transform.position += new Vector3(OwnerCharacter.ForwardDirection * SpawnOffset.x,SpawnOffset.y,SpawnOffset.z);
                
                vfx.Activate(true);    
            }
            else
            {
                VFXComponent vfx = GameplayLibrary.SpawnVFX(TestVFX, OwnerCharacter.transform.position);
                if (FlipToForwardDirection)
                {
                    vfx.gameObject.GetComponent<SpriteRenderer>().flipX = OwnerCharacter.ForwardDirection < 0;
                }
                vfx.transform.position += new Vector3(OwnerCharacter.ForwardDirection * SpawnOffset.x,SpawnOffset.y,SpawnOffset.z);
                vfx.Activate(true);
            }
            
        }
    }
}