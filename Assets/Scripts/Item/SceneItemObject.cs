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
        public BoxCollider2D ItemBoxCollider { get; private set; }
        
        private void Awake()
        {
            ItemSpriteRenderer = gameObject.AddOrGetComponent<SpriteRenderer>();
            //ItemRigidbody = gameObject.AddOrGetComponent<Rigidbody2D>();
            ItemBoxCollider = gameObject.AddOrGetComponent<BoxCollider2D>();
            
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
            
            ItemSpriteRenderer.sprite = itemData.ItemSprite;
            _itemInstance = itemData.CreateItemInstance(ItemStackCount);
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                Debug.Log("Item : Player Entered");
                if (other.GetComponent<InventoryComponent>() is {} inventory)
                {
                    if (inventory.TryAddItem(_itemInstance))
                    {
                        GameplayLibrary.Destroy(gameObject);
                    }
                }
            }
        }
    }
}