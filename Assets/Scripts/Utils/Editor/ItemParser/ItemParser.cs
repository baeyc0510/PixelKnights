// /*
// * Class: ItemParser
// * Author: 최대원
// * Created: 2024년 5월 01일 수요일
// * Description: 아이템 데이터를 가져오는 파서
// */
// using Item;
// using System;
// using System.Collections;
// using System.Collections.Generic;
// using UnityEditor;
// using UnityEngine;
// using UnityEngine.UIElements;
// using UnityEngine.AddressableAssets;
// using System.Linq;
// using AbilitySystem.Ability;
// using UnityEditor.AddressableAssets.Settings.GroupSchemas;
// using UnityEditor.AddressableAssets.Settings;
// using UnityEditor.AddressableAssets;
//
// public class ItemParser : ParserBase
// {
//
//     private const string _sheetId = "512534109";
//     private const string _documentId = "1YMX6NIRUKtHVDHTJrVRIqRRLQcMoRm6JeBQ49qtgwL8";
//
//     private Button _parsingButton;
//     private Label _parsingLabel;
//
//     [MenuItem("Tools/ItemConverter")]
//     private static void OpenPanel()
//     {
//
//         CreateWindow<ItemParser>();
//
//     }
//
//     private void OnEnable()
//     {
//
//         _parsingButton = new Button(HandleClick);
//         _parsingButton.text = "아이템 생성";
//
//         _parsingLabel = new();
//         _parsingLabel.text = "State";
//
//         rootVisualElement.Add(_parsingButton);
//         rootVisualElement.Add(_parsingLabel);
//     }
//
//     private void HandleClick()
//     {
//
//         _parsingLabel.text = "변환중.....";
//         GetFromData(_documentId, _sheetId, AnalysisData);
//
//     }
//
//     private string GenerateItemName(string[] arr) 
//     {
//
//         return $"Item_{int.Parse(arr[0]):000}_{arr[2]}";
//
//     }
//
//     private void AnalysisData(bool success, string data)
//     {
//
//         if (success)
//         {
//
//             var x = Addressables.LoadResourceLocationsAsync("Item", typeof(ItemData));
//
//             x.WaitForCompletion();
//
//
//             Dictionary<int, ItemData> itemDataContainer = new();
//
//             foreach (var item in x.Result)
//             {
//
//                 var h = Addressables.LoadAssetAsync<ItemData>(item.PrimaryKey);
//                 h.WaitForCompletion();
//
//                 var obj = h.Result;
//
//                 itemDataContainer.Add(obj.ItemId, obj);
//
//
//             }
//
//
//
//             var len = data.Split('\n');
//
//             for (int i = 0; i < len.Length; i++)
//             {
//
//                 if (i == 0) continue;
//
//                 var arr = len[i].Split("\t");
//
//                 if (itemDataContainer.TryGetValue(int.Parse(arr[0]), out var item))
//                 {
//
//                     item.SetItemData(arr);
//
//                     var name = GenerateItemName(arr);
//
//                     if (item.name != name)
//                     {
//
//                         AssetDatabase.RenameAsset($"Assets/@Resources/Data/Item/{item.name}.asset", name);
//
//                     }
//
//                     EditorUtility.SetDirty(item);
//
//                 }
//                 else
//                 {
//
//                     item = ScriptableObject.CreateInstance<ItemData>();
//                     item.name = GenerateItemName(arr);
//                     item.SetItemData(arr);
//
//                     AssetDatabase.CreateAsset(item, $"Assets/@Resources/Data/Item/{item.name}.asset");
//                     EditorUtility.SetDirty(item);
//                 }
//
//                 var settings = AddressableAssetSettingsDefaultObject.Settings;
//                 if (settings != null)
//                 {
//                     AddressableAssetGroup targetGroup = settings.FindGroup("Item");
//                     if (targetGroup == null)
//                     {
//                         targetGroup = settings.CreateGroup("Item", false, false, false, null, typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
//                     }
//                     AddressableAssetEntry entry =
//                         settings.CreateOrMoveEntry(AssetDatabase.AssetPathToGUID($"Assets/@Resources/Data/Item/{item.name}.asset"), targetGroup);
//                     entry.address = item.name;
//
//                     settings.AddLabel("Item", true);
//                     entry.labels.Add("Item");
//
//                     settings.SetDirty(AddressableAssetSettings.ModificationEvent.EntryMoved, entry, true);
//                     AssetDatabase.SaveAssets();
//                 }
//
//             }
//
//             _parsingLabel.text = "변환 완료";
//
//         }
//         else
//         {
//
//             _parsingLabel.text = "실패";
//
//         }
//
//     }
//
// }
