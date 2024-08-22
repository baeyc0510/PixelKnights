/*
 * Class: ItemDropDatabase
 * Author: Yuchan Bae
 * Created: 2024년 8월 22일 목요일
 * Description: (Write DESCRIPTION)
 */

using Item;
using System.Collections.Generic;
using UnityEngine;

namespace Database
{
    [CreateAssetMenu(fileName = "ItemDropTables", menuName = "Database/ItemDropTables")]
    public class ItemDropDatabase : DatabaseScriptableObject
    {
        [SerializeField]
        private List<ItemDropTableData> _itemDropTables = new List<ItemDropTableData>();
        public List<ItemDropTableData> ItemDropTables => _itemDropTables;
    }
}