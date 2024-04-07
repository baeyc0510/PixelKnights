/*
 * Class: Ability_EnemyDie
 * Author: Yuchan Bae
 * Created: 2024년 4월 7일 일요일
 * Description: (Write DESCRIPTION)
 */

using Character;
using Controller.AI;
using Interaction;
using Inventory;
using Utils;

namespace AbilitySystem.Ability
{
    public class Ability_Die : AbilityBase
    {
        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
            Die();
        }
        
        protected void Die()
        {
            OwnerCharacter.PlayAnimation("Die");
            
            if (OwnerCharacter.CompareTag("Enemy"))
            {
                AIController _controller = OwnerCharacter.GetController<AIController>();
                // 캐릭터 사망시 플레이어에게 골드 지급
                if (_controller?.Target != null)
                {
                    CharacterBase targetCharacter = _controller.Target.GetComponent<CharacterBase>();
                
                    if (targetCharacter is IInventoryInterface inventoryInterface)
                    {
                        InventoryComponent inventory = inventoryInterface.GetInventory();

                        if (OwnerCharacter is IEnemyInterface enemyInterface)
                        {
                            int droppedGold = enemyInterface.GetDropGold();
                            inventory.Gold += droppedGold;
                        }
                    }
                }
            }

            this.WaitSeconds(3f, (() =>
            {
                Destroy(OwnerCharacter.gameObject);
                EndAbility();
            }));
        }
    }
}