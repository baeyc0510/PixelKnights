using AbilitySystem;
using AbilitySystem.Effect;
using Database;
using Item;
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Utils.Editor.Database
{
    public class ItemDatabaseEditorWindow : EditorWindow
    {
        private ItemDatabase itemDatabase;
        private Vector2 tableScrollPos;
        private Vector2 itemEditorScrollPos;
        private int selectedRowIndex = -1;
        private ItemData selectedData;
        private SortableTable sortableTable = new SortableTable();
        
        [MenuItem("Window/Database Editor/Item Database Editor")]
        public static void ShowWindow()
        {
            GetWindow<ItemDatabaseEditorWindow>("Item Database Editor");
        }

        void OnGUI()
        {
            if (itemDatabase == null)
            {
                itemDatabase = DatabaseLoader<ItemDatabase>.GetOrCreateDatabase();    
            }

            if (itemDatabase != null)
            {
                EditorGUILayout.Space();

                // 전체 레이아웃을 두 개의 영역으로 나눔
                EditorGUILayout.BeginHorizontal();

                EditorGUILayout.BeginVertical(GUILayout.Width(position.width / 3));

                List<ItemData> items = itemDatabase.Items;

                EditorGUILayout.LabelField("Items", EditorStyles.boldLabel);
                tableScrollPos = EditorGUILayout.BeginScrollView(tableScrollPos);

                // 테이블 헤더
                EditorGUILayout.BeginHorizontal();
                // 테이블 헤더 및 정렬
                string[] headers = new string[] { "ID", "Name","Type","Cost" };
                var sortSelectors = new Dictionary<string, Func<ItemData, object>>
                {
                    { "ID", item => item.ItemId },
                    { "Name", item => item.ItemName },
                    { "Type", item => item.ItemType },
                    { "Cost", item => item.SellCost },
                };
                sortableTable.DisplaySortableTableHeader(headers, items, sortSelectors, new float[] { 50, 150,100,100 }, () =>
                {
                    // 정렬 후 데이터베이스 상태 변경
                    EditorUtility.SetDirty(itemDatabase);
                });
                
                EditorGUILayout.EndHorizontal();

                for (int i = 0; i < items.Count; i++)
                {
                    var itemData = items[i];

                    EditorGUILayout.BeginHorizontal();

                    if (GUILayout.Button(itemData.ItemId.ToString(), GUILayout.MaxWidth(50)))
                    {
                        selectedRowIndex = i;
                        selectedData = itemData;
                        GUI.FocusControl("");
                        EditorUtility.SetDirty(itemDatabase);
                    }

                    EditorGUILayout.LabelField(itemData.ItemName, GUILayout.MaxWidth(150));
                    EditorGUILayout.LabelField(itemData.ItemType.ToString(), GUILayout.MaxWidth(100));
                    EditorGUILayout.LabelField(itemData.SellCost.ToString(), GUILayout.MaxWidth(100));

                    GUILayout.FlexibleSpace();
                    
                    if (GUILayout.Button("Delete", GUILayout.Width(60)))
                    {
                        items.RemoveAt(i);
                        if (selectedRowIndex == i)
                        {
                            selectedRowIndex = -1;
                            selectedData = null;
                            GUI.FocusControl("");
                        }

                        EditorGUILayout.EndHorizontal();
                        break;
                    }

                    EditorGUILayout.EndHorizontal();
                }

                EditorGUILayout.EndScrollView();
                
                if (GUILayout.Button("Add New Item", GUILayout.Height(25)))
                {
                    var newItem = new ItemData();
                    items.Add(newItem);

                    selectedRowIndex = items.Count - 1;
                    selectedData = newItem;

                    EditorUtility.SetDirty(itemDatabase);
                }

                EditorGUILayout.EndVertical();

                EditorGUILayout.BeginVertical(GUILayout.Width(2 * position.width / 3));

                if (selectedData == null)
                {
                    EditorUtilityHelper.DrawSelectIdInstruction();
                }
                
                if (selectedData != null)
                {
                    EditorGUILayout.LabelField($"Edit Item {selectedData.ItemName}", EditorStyles.boldLabel);
                    itemEditorScrollPos = EditorGUILayout.BeginScrollView(itemEditorScrollPos);
                    
                    EditorUtilityHelper.SetPrivateField("_itemId", EditorGUILayout.IntField("ID", selectedData.ItemId), selectedData);
                    EditorUtilityHelper.SetPrivateField("_itemName", EditorGUILayout.TextField("Name", selectedData.ItemName),
                        selectedData);
                    EditorUtilityHelper.SetPrivateField("_itemType",
                        (EItemType)EditorGUILayout.EnumPopup("Type", selectedData.ItemType), selectedData);
                    EditorUtilityHelper.SetPrivateField("_itemSprite",
                        (Sprite)EditorGUILayout.ObjectField("Sprite", selectedData.ItemSprite, typeof(Sprite), false), selectedData);
                    EditorUtilityHelper.SetPrivateField("_descriptionText",
                        EditorGUILayout.TextField("Description", selectedData.DescriptionText), selectedData);
                    EditorUtilityHelper.SetPrivateField("_sellCost",
                        EditorGUILayout.IntField("Sell Cost", selectedData.SellCost), selectedData);
                    EditorUtilityHelper.SetPrivateField("_maxStackSize",
                        EditorGUILayout.IntField("Max Stack Size", selectedData.MaxStackSize), selectedData);
                    EditorUtilityHelper.SetPrivateField("_maxBuyCount",
                        EditorGUILayout.IntField("Max Buy Count", selectedData.MaxBuyCount), selectedData);
            

                    // 리스트 필드 처리
                    EditorUtilityHelper.DisplayListField<EffectData>(selectedData, "_itemEffects", "Item Effects");
                    EditorUtilityHelper.DisplayListField<AbilityGrantInfo>(selectedData, "_abilitiesToGrant", "Abilities to Grant");
                    EditorUtilityHelper.DisplayListField<int>(selectedData, "_sellItem", "Sell Items");

                    EditorGUILayout.EndScrollView();
                }
                if (selectedRowIndex!= -1 && GUILayout.Button("Save", GUILayout.Height(25)))
                {
                    EditorUtility.SetDirty(itemDatabase);
                    DatabaseLoader<ItemDatabase>.SaveToJson();
                }
                
                EditorGUILayout.EndVertical();

                // 수평 레이아웃 끝
                EditorGUILayout.EndHorizontal();
            }
            else
            {
                EditorGUILayout.LabelField("Select a Item to edit.");
            }
        }
    }
}
