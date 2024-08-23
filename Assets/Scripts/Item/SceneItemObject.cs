/*
 * Class: SceneItemObject
 * Author: Yuchan Bae
 * Created: 2024년 4월 8일 월요일
 * Description: 씬에 배치되는 아이템 오브젝트의 컴포넌트
 */

using InventorySystem;
using UnityEngine;
using Utils;

namespace Item
{
    public class SceneItemObject : SceneObject
    {
        public int ItemId = -1;
        public int ItemStackCount = 1;
        private ItemInstance _itemInstance = null;
        public SpriteRenderer ItemSpriteRenderer { get; private set; }
        //public Rigidbody2D ItemRigidbody { get; private set; }
        public Rigidbody2D ItemRigidbody { get; private set; }
        public BoxCollider2D ItemBoxCollider { get; private set; }

        protected override bool Initialize()
        {
            base.Initialize();
            gameObject.layer = LayerMask.NameToLayer("Item");
            ItemSpriteRenderer = gameObject.AddOrGetComponent<SpriteRenderer>();
            ItemRigidbody = gameObject.AddOrGetComponent<Rigidbody2D>();
            ItemBoxCollider = gameObject.AddOrGetComponent<BoxCollider2D>();

            ItemSpriteRenderer.sortingOrder = (int)EDefaultOrders.Item;
            ItemRigidbody.bodyType = RigidbodyType2D.Dynamic;
            
            ItemBoxCollider.size = new Vector2(0.5f, 0.5f);
            transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);

            ItemData itemData = Managers.DataManager.GetItemData(ItemId);
            
            if (itemData != null)
            {
                Init(itemData);
            }

            return true;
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
            _itemInstance.StackCount = ItemStackCount;
        }

        public void Init(ItemInstance itemInstance)
        {
            if (itemInstance == null || (itemInstance != null && itemInstance.StackCount <= 0))
            {
                GameplayLibrary.Destroy(gameObject);
                return;
            }

            ItemId = itemInstance.Data.ItemId;
            ItemSpriteRenderer.sprite = itemInstance.Data.ItemSprite;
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
    }
}