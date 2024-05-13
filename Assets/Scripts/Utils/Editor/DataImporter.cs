using AbilitySystem;
using AbilitySystem.Effect;
using Character;
using UnityEditor;
using UnityEngine;
using System.IO;
using ExcelDataReader;
using Item;
using System;
using System.Collections.Generic;
using System.Data;
using Object = UnityEngine.Object;

namespace Utils.Editor
{
    public class DataImporter : EditorWindow
    {
        private const int _itemDataSheetIdx = 0;
        private const int _questDataSheetIdx = 1;
        private const int _monsterDropsSheetIdx = 2;
        private const int _itemDropTableSheetIdx = 3;
        
        
        private const string _excelPath = "Assets/@Resources/Data/ContentData.xlsx";
        private const string _itemOutputPath = "Assets/@Resources/Data/Item";
        private const string _characterPath = "Assets/@Resources/Prefabs/Characters";
        private const string _effectsPath = "Assets/@Resources/Data/Item";
        private const string _abilitiesPath = "Assets/@Resources/Prefabs/Ability";
        private const string _dropTablePath = "Assets/@Resources/Data";
        
        private static Dictionary<int, GameObject> _characterPrefabs;
        private static Dictionary<string, EffectData> _effectDataAssets;
        private static HashSet<string> _abilityNames;
        private static Dictionary<int,ItemDropTable> _itemDropTables;
        
        [MenuItem("Tools/Import Item Data from Excel")]
        public static void ShowWindow()
        {
            EditorWindow.GetWindow(typeof(DataImporter));
        }

        private void OnGUI()
        {
            if (GUILayout.Button("Import Items from Excel"))
            {
                CacheEffectData();
                CacheAbilityNames();
                ImportItemsFromExcel();
            }
        }
        
        
        private static void CacheCharacterPrefabs()
        {
            _characterPrefabs = new Dictionary<int, GameObject>();
            
            string[] characterFiles = Directory.GetFiles(_characterPath, "*.asset",SearchOption.AllDirectories);

            foreach (string filePath in characterFiles)
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(filePath);
                GameObject prefabInstance = PrefabUtility.InstantiatePrefab(prefab) as GameObject;

                if (prefabInstance != null && prefabInstance.TryGetComponent<CharacterBase>(out var character))
                {
                    if (!_characterPrefabs.TryAdd(character.CharacterID, prefabInstance))
                    {
                        Object.DestroyImmediate(prefabInstance);
                    }
                }
            }
        }
        private static void CacheEffectData()
        {
            _effectDataAssets = new Dictionary<string, EffectData>();
            string[] effectFiles = Directory.GetFiles(_effectsPath, "*.asset",SearchOption.AllDirectories);

            foreach (string file in effectFiles)
            {
                string fileName = Path.GetFileNameWithoutExtension(file);
                EffectData effect = AssetDatabase.LoadAssetAtPath<EffectData>(file);
                if (effect != null && !_effectDataAssets.ContainsKey(fileName))
                {
                    _effectDataAssets[fileName] = effect;
                }
            }
        }

        private static void CacheAbilityNames()
        {
            _abilityNames = new HashSet<string>();
            string[] abilityFiles = Directory.GetFiles(_abilitiesPath, "*.asset",SearchOption.AllDirectories);

            foreach (var file in abilityFiles)
            {
                string fileName = Path.GetFileNameWithoutExtension(file);
                _abilityNames.Add(fileName.Replace("Ability_", ""));
            }
        }

        private static void CacheItemDropTables()
        {
            _itemDropTables = new Dictionary<int, ItemDropTable>();
            
            int startRow = 4;
            int startColumn = 1;
            using (FileStream stream = File.Open(_excelPath, FileMode.Open, FileAccess.Read))
            {
                using (IExcelDataReader excelReader = ExcelReaderFactory.CreateReader(stream))
                {
                    DataSet result = excelReader.GetSchemaTable()?.DataSet;
                    DataTable table = result?.Tables[_itemDropTableSheetIdx];

                    if (table != null)
                    {
                        int prevTableId = -1;
                        ItemDropTable dropTable = new ItemDropTable();
                        
                        for (int i = startRow; i < table.Rows.Count; i++)
                        {
                            DataRow row = table.Rows[i];

                            int tableId = int.Parse(row[startColumn].ToString());

                            if (tableId != prevTableId)
                            {
                                _itemDropTables.TryAdd(prevTableId, dropTable);
                                prevTableId = tableId;
                                dropTable = new ItemDropTable();
                            }

                            ItemDropInfo dropInfo = new ItemDropInfo();
                            
                            dropInfo.ItemID = int.Parse(row[startColumn + 1].ToString());
                            dropInfo.DropRate = float.Parse(row[startColumn + 2].ToString());
                            dropInfo.DropType = GetItemDropType(row[startColumn + 3].ToString());

                            if (dropInfo.DropType == EItemDropType.Independent)
                            {
                                dropTable.IndependentTrialDrops.Add(dropInfo);
                            }
                            else if (dropInfo.DropType == EItemDropType.Single)
                            {
                                dropTable.SingleTrialDrops.Add(dropInfo);
                            }
                        }
                        _itemDropTables.TryAdd(prevTableId, dropTable);
                    }
                }
            }
        }
        
        private static void ImportItemsFromExcel()
        {
            int startRow = 4;
            int startColumn = 1;
            using (FileStream stream = File.Open(_excelPath, FileMode.Open, FileAccess.Read))
            {
                using (IExcelDataReader excelReader = ExcelReaderFactory.CreateReader(stream))
                {
                    DataSet result = excelReader.GetSchemaTable()?.DataSet;
                    DataTable table = result?.Tables[_itemDataSheetIdx]; // 첫 번째 시트 가져오기

                    if (table != null)
                    {
                        for (int i = startRow; i < table.Rows.Count; i++)
                        {
                            ItemProperties props = new ItemProperties(); 
                            
                            DataRow row = table.Rows[i];

                            props.ItemId = int.Parse(row[startColumn].ToString());
                            props.ItemType = GetItemType(row[startColumn + 1].ToString()); 
                            props.ItemName = row[startColumn + 2].ToString();
                            string spritePath = row[startColumn + 2].ToString();
                            props.ItemSprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
                            props.DescriptionText = row[startColumn + 3].ToString();
                            props.SellCost = int.Parse(row[startColumn + 4].ToString());
                            props.MaxStackSize = int.Parse(row[startColumn + 5].ToString());
                            string effectListString = row[startColumn + 6].ToString();
                            string[] effectNames = effectListString.Split(',');
                            foreach (string effectName in effectNames)
                            {
                                string trimmedEffectName = effectName.Trim();
                                if (_effectDataAssets.TryGetValue(trimmedEffectName, out EffectData effect))
                                {
                                    props.ItemEffects.Add(effect);
                                }
                            }
                            
                            string abilityListString = row[startColumn + 7].ToString();
                            string[] abilityGrantInfos = abilityListString.Split(',');
                            foreach (var grantInfoString in abilityGrantInfos)
                            {
                                string entry = grantInfoString.Substring(1, grantInfoString.Length - 2);
                                string[] parts = entry.Split(':');
                                
                                AbilityGrantInfo info = new AbilityGrantInfo();

                                if (Enum.TryParse(parts[0], out EAbilityGrantPolicy policy))
                                {
                                    info.AbilityGrantPolicy = policy;
                                }
                                
                                if (_abilityNames.Contains(parts[1]))
                                {
                                    AbilitySpec spec = new AbilitySpec(parts[1], int.Parse(parts[2]));
                                    info.AbilityToGrant = spec;
                                    
                                    props.AbilitiesToGrant.Add(info);
                                }
                            }
                            
                            
                            string assetName = $"Item_{props.ItemId:D3}_{props.ItemName}";
                            string assetPath = $"{_itemOutputPath}{assetName}.asset";
                            ItemData itemData = AssetDatabase.LoadAssetAtPath<ItemData>(assetPath);

                            if (itemData == null)
                            {
                                itemData = ScriptableObject.CreateInstance<ItemData>();
                            }
                            
                            itemData.SetItemProperties(props);
                            
                            AssetDatabase.CreateAsset(itemData, assetPath);
                            EditorUtility.SetDirty(itemData);
                        }
                    }

                    AssetDatabase.SaveAssets();
                    AssetDatabase.Refresh();
                }
            }

            Debug.Log("Excel item data import completed.");
        }

        private static void ImportMonsterDropData()
        {
            int startRow = 4;
            int startColumn = 1;
            using (FileStream stream = File.Open(_excelPath, FileMode.Open, FileAccess.Read))
            {
                using (IExcelDataReader excelReader = ExcelReaderFactory.CreateReader(stream))
                {
                    DataSet result = excelReader.GetSchemaTable()?.DataSet;
                    DataTable table = result?.Tables[_monsterDropsSheetIdx];

                    if (table != null)
                    {
                        MonsterDropTable monsterDropTable = new MonsterDropTable();
                        for (int i = startRow; i < table.Rows.Count; i++)
                        {
                            DataRow row = table.Rows[i];
                            MonsterDropData monsterDropData = new MonsterDropData();
                            
                            monsterDropData.MonsterId = int.Parse(row[startColumn].ToString());
                            int tableId = int.Parse(row[startColumn + 1].ToString());
                            
                            if (_itemDropTables.TryGetValue(tableId, out ItemDropTable dropTable))
                            {
                                monsterDropData.DropItemTable = dropTable;
                            }

                            monsterDropData.DropGold = int.Parse(row[startColumn + 2].ToString());
                            monsterDropTable.Table.Add(monsterDropData);
                        }

                        string json = JsonUtility.ToJson(monsterDropTable);
                        File.WriteAllText($"{Application.dataPath}/{_dropTablePath}/MonsterDropTable.json", json);
                    }
                }
            }
        }

        private static EItemType GetItemType(string typeName)
        {
          return EItemType.Armor;
        }

        private static EItemDropType GetItemDropType(string typeName)
        {
            return EItemDropType.Independent;
        }
        
    }
}