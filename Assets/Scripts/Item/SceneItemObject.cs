using System;
using UnityEngine;
using UnityEngine.Serialization;
using Utils;

namespace Item
{
    public class SceneItemObject : SceneObject
    {
        public ItemData ItemDef = null;
        public SpriteRenderer ItemSpriteRenderer { get; private set; }
        public Rigidbody2D ItemRigidbody { get; private set; }
        public BoxCollider2D ItemBoxCollider { get; private set; }
        
        private void Awake()
        {
            gameObject.layer = Managers.ItemLayer;
            ItemSpriteRenderer = gameObject.AddOrGetComponent<SpriteRenderer>();
            ItemRigidbody = gameObject.AddOrGetComponent<Rigidbody2D>();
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
        }
    }
}