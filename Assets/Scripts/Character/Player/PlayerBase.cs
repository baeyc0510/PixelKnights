/*
 * Class: PlayerBase
 * Author: Yuchan Bae
 * Created: 2024년 3월 29일 금요일
 * Description: 모든 플레이어블 캐릭터의 Base 클래스
 */

using AbilitySystem;
using Interaction;
using Inventory;
using Scene;
using UnityEngine;
using Utils;

namespace Character.Player
{
    public class PlayerBase : CharacterBase, IInventoryInterface
    {
        private InventoryComponent _inventory = null;

        protected override bool Initialize()
        {
            base.Initialize();
            _inventory = gameObject.AddOrGetComponent<InventoryComponent>();
            return true;
        }

        public InventoryComponent GetInventory()
        {
            return _inventory;
        }

        public override void Die()
        {

            if (ASC.HasTag(EGameplayTag.Ability_Die))
            {
                return;
            }

            ASC.TryActivateAbility(new AbilitySpec("PlayerDie"));

        }
        protected override void Update()
        {
            base.Update();
            if(Mathf.InverseLerp(0, ASC.GetAttributeSet().MaxHealth, ASC.GetAttributeSet().Health) <= 0.25f)
            {

                (Managers.Gameplay.GetCurrentScene() as PlayScene).SetVolume(1f);

            }
            else 
            {

                (Managers.Gameplay.GetCurrentScene() as PlayScene).SetVolume(0f);

            }
        }
    }
}