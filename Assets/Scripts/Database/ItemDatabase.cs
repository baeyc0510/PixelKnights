/*
 * Class: ItemDatabase
 * Author: Yuchan Bae
 * Created: 오후 2:15:57
 * Description: (Write DESCRIPTION)
 */

using Item;
using System.Collections.Generic;
using UnityEngine;

namespace Database
{
    [CreateAssetMenu(fileName = "ItemDatabase", menuName = "Database/ItemDatabase")]
    public class ItemDatabase : DatabaseScriptableObject
    {
        [SerializeField] private List<ItemData> _items = new List<ItemData>();
        
        public List<ItemData> Items => _items;
        
        // 캐릭터 ID로 데이터를 검색하는 메서드
        public ItemData GetItemDataByID(int id)
        {
            return _items.Find(item => item.ItemId == id);
        }
    }
}