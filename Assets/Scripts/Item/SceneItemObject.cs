using System;
using Inventory;
using UnityEngine;
using UnityEngine.Serialization;
using Utils;

namespace Item
{
    public class SceneItemObject : SceneObject
    {
        public ItemData ItemDef = null;
        public int ItemStackCount = 1;
        private ItemInstance _itemInstance = null;
        public SpriteRenderer ItemSpriteRenderer { get; private set; }
        //public Rigidbody2D ItemRigidbody { get; private set; }
        public Rigidbody2D ItemRigidbody { get; private set; }
        public BoxCollider2D ItemBoxCollider { get; private set; }
        
        private void Awake()
        {
            gameObject.layer = LayerMask.NameToLayer("Item");
            ItemSpriteRenderer = gameObject.AddOrGetComponent<SpriteRenderer>();
            ItemRigidbody = gameObject.AddOrGetComponent<Rigidbody2D>();
            ItemBoxCollider = gameObject.AddOrGetComponent<BoxCollider2D>();

            ItemSpriteRenderer.sortingOrder = (int)EDefaultOrders.Item;
            ItemRigidbody.bodyType = RigidbodyType2D.Dynamic;
            
            ItemBoxCollider.size = new Vector2(0.5f, 0.5f);
            transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            if (ItemDef != null)
            {
                Init(ItemDef);
            }
        }

        public void Init(ItemData itemData)
        {
            if (itemData == null)
            {
                GameplayLibrary.Destroy(gameObject);
                return;
            }

            ItemDef = itemData;
            ItemSpriteRenderer.sprite = itemData.ItemSprite;
            _itemInstance = itemData.CreateItemInstance(ItemStackCount);
            _itemInstance.StackCount = ItemStackCount;
        }

        public void Init(ItemInstance itemInstance)
        {
            if (itemInstance == null || (itemInstance != null && itemInstance.StackCount <= 0))
            {
                GameplayLibrary.Destroy(gameObject);
                return;
            }

            ItemDef = itemInstance.Data;
            ItemSpriteRenderer.sprite = ItemDef.ItemSprite;
            _itemInstance = itemInstance;
            ItemStackCount = _itemInstance.StackCount;
        }

        public bool TryPickUpItem(InventoryComponent newOwner)
        {
            if (newOwner != null)
            {
                if (newOwner.TryAddItem(_itemInstance))
                {
                    float direction = newOwner.transform.position.x - transform.position.x;
                    float velocityX = Mathf.Clamp(direction, -1.0f, 1.0f);
                    
                    ItemRigidbody.AddForce(new Vector2(velocityX,1.0f)*ItemRigidbody.mass*2.5f,ForceMode2D.Impulse);
                    this.WaitSeconds(0.1f, () => { ItemSpriteRenderer.color = new Color(1.0f, 1.0f, 1.0f, 0.5f); });
                    this.WaitSeconds(0.3f, () => { GameplayLibrary.Destroy(gameObject);});
                    
                    return true;
                }
            }

            return false;
        }

        private void FixedUpdate()
        {
            // if (ItemRigidbody.bodyType == RigidbodyType2D.Dynamic)
            // {
            //     Bounds bounds = ItemBoxCollider.bounds;
            //     Vector2 colliderBottomCenter = new Vector2(bounds.center.x, bounds.min.y);
            //     // OverlapCircle을 사용하여 지면 체크
            //     if (Physics2D.OverlapCircle(colliderBottomCenter, 0.0001f, GameplayLibrary.GroundLayer))
            //     {
            //         ItemRigidbody.bodyType = RigidbodyType2D.Kinematic;
            //         ItemRigidbody.velocity = Vector2.zero;
            //     }
            // }
        }
    }
}