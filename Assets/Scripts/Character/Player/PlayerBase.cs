/*
 * Class: PlayerBase
 * Author: Yuchan Bae
 * Created: 2024년 3월 29일 금요일
 * Description: 모든 플레이어블 캐릭터의 Base 클래스
 */

using Inventory;
using UnityEngine;
using Utils;

namespace Character.Player
{
    public class PlayerBase : CharacterBase, IInventoryInterface
    {
        private InventoryComponent _inventory = null;

        private int _jumpStack = 0;
        protected override void Awake()
        {
            base.Awake();
            _inventory = gameObject.AddOrGetComponent<InventoryComponent>();
        }

        public InventoryComponent GetInventory()
        {
            return _inventory;
        }

        // 플레이어 캐릭터는 2단 점프 가능
        public override bool CanJump
        {
            get
            {
                if (_jumpStack < 2 && CharacterState != ECharacterState.Die)
                {
                    return true;
                }
                return false;
            }
        }
        
        public override void Jump()
        {
            if (CanJump)
            {
                if (!IsGrounded)
                {
                    characterRigidbody.velocity = Vector3.zero;
                }
                base.Jump();
                _jumpStack++;
            } 
        }

        protected override void OnCollisionEnter2D(Collision2D other)
        {
            base.OnCollisionEnter2D(other);
            _jumpStack = 0;
        }
        
    }
}