/*
 * Class: PlayerBase
 * Author: Yuchan Bae
 * Created: 2024년 3월 29일 금요일
 * Description: 모든 플레이어블 캐릭터의 Base 클래스
 */

using AbilitySystem;
using GameplayTagSystem;
using Interaction;
using InventorySystem;
using Scene;
using System;
using UnityEngine;
using Utils;

namespace Character.Player
{
    [Serializable]
    public class PlaySaveData : CharacterSaveData
    {
    }
    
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
            if (ASC.HasTag(GameplayTags.Ability_Die))
            {
                return;
            }

            ASC.TryActivateAbilityByTag(GameplayTags.Ability_Die);
        }
    }
}