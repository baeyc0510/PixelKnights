/*
 * Class: Ability_Attack
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: 단순한 기본 공격 어빌리티
 */

using Character;
using Interaction;
using Inventory;
using Item;
using UnityEngine;
using UnityEngine.InputSystem;
using Utils;

namespace AbilitySystem.Ability
{
    public class Ability_PickUpItem : AbilityBase
    {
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

            foreach (var itemCollider in items)
            {
                if (itemCollider.gameObject.TryGetComponent<SceneItemObject>(out SceneItemObject item))
                {
                    if (item.TryPickUpItem(_inventory))
                    {
                        break;
                    }
                }
            }
        }
    }
}