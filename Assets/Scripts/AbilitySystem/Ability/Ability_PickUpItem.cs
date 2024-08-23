/*
 * Class: Ability_PickUpItem
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: 아이템 줍기 어빌리티
 */

using Character;
using Interaction;
using InventorySystem;
using Item;
using Sound;
using UnityEngine;
using UnityEngine.InputSystem;
using Utils;

namespace AbilitySystem.Ability
{
    public class Ability_PickUpItem : AbilityBase
    {
        public AudioClip PlayClip;
        public float PickUpRange = 1.0f;
        private InventoryComponent _inventory;
        public override void Init(AbilitySystemComponent ownerASC, AbilitySpec spec)
        {
            base.Init(ownerASC, spec);
            AbilityType = EAbilityActivationType.Active;
            InstancingPolicy = EAbilityInstancingPolicy.InstancePerCharacter;
            
            if (OwnerCharacter is IInventoryInterface inventoryInterface)
            {
                _inventory = inventoryInterface.GetInventory();
            }

        }

        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
            PickUpItem();
            EndAbility();
        }

        private void PickUpItem()
        {
            Collider2D[] items = Physics2D.OverlapCircleAll(OwnerCharacter.transform.position, PickUpRange / 2,
                GameplayLibrary.ItemLayer);

            SceneItemObject closestItem = null;
            
            foreach (var itemCollider in items)
            {
                if (itemCollider.gameObject.TryGetComponent<SceneItemObject>(out SceneItemObject item))
                {
                    if (closestItem == null)
                    {
                        closestItem = item;
                    }
                    else
                    {
                        float prev = Mathf.Abs(closestItem.transform.position.x - OwnerCharacter.transform.position.x);
                        float current = Mathf.Abs(item.transform.position.x - OwnerCharacter.transform.position.x);

                        if (current < prev)
                        {
                            closestItem = item;
                        }
                    }
                }
            }

            if (closestItem != null)
            {
                Managers.SoundManager.PlaySound(PlayClip, ESoundType.SFX, "", false);
                closestItem.TryPickUpItem(_inventory);
            }
        }
    }
}