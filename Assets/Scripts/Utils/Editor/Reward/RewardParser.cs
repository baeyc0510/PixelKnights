/*
* Class: RewardParser
* Author: 최대원
* Created: 2024년 5월 07일 화요일
* Description: 보상 파싱 에디터
*/

using Item;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UIElements;

public class RewardParser : ParserBase
{

    private const string _sheetId = "1463561289";
    private const string _documentId = "1YMX6NIRUKtHVDHTJrVRIqRRLQcMoRm6JeBQ49qtgwL8";

    private Button _parsingButton;
    private Label _parsingLabel;

    [MenuItem("Tools/RewardConverter")]
    private static void OpenPanel()
    {

        CreateWindow<RewardParser>();

    }

    private void OnEnable()
    {

        _parsingButton = new Button(HandleBtnClick);
        _parsingButton.text = "변환";

        _parsingLabel = new Label("State");

        rootVisualElement.Add(_parsingButton);
        rootVisualElement.Add(_parsingLabel);

    }

    private void HandleBtnClick()
    {

        GetFromData(_documentId, _sheetId, HandleProcessComplete);

    }

    private void HandleProcessComplete(bool complete, string data)
    {

        if (complete)
        {

            _parsingLabel.text = "변환 중";

            Dictionary<int, List<RewardData>> rewardContainer = new();

            var len = data.Split('\n');

            for(int i = 0; i < len.Length; i++)
            {

                if (i == 0) continue;

                var line = len[i];

                var l = line.Split('\t');

                var id = int.Parse(l[0]);
                var rdata = CreateRewardData(l);

                if (rewardContainer.ContainsKey(id))
                {

                    rewardContainer[id].Add(rdata);

                }
                else
                {

                    rewardContainer.Add(id, new List<RewardData> { rdata });

                }

            }

            CreateSO(rewardContainer);

        }
        else
        {

            _parsingLabel.text = "변환 실패";

        }

    }

    private string GetPath(int rewardID)
    {

        return $"Assets/@Resources/Data/Reward/Reward_{rewardID}.asset";

    }

    private void CreateSO(Dictionary<int, List<RewardData>> parsingData)
    {

        var rewardHandle = Addressables.LoadResourceLocationsAsync("Reward", typeof(RewardDataSO));
        rewardHandle.WaitForCompletion();

        Dictionary<int, RewardDataSO> rewardContainer = new();

        foreach (var item in rewardHandle.Result)
        {

            var h = Addressables.LoadAssetAsync<RewardDataSO>(item.PrimaryKey);
            h.WaitForCompletion();

            var obj = h.Result;

            rewardContainer.Add(obj.RewardDataID, obj);

        }


        foreach (var item in parsingData)
        {

            if (rewardContainer.TryGetValue(item.Key, out var data))
            {

                data.SetUpData(item.Key, item.Value);

                EditorUtility.SetDirty(data);

            }
            else
            {

                data = ScriptableObject.CreateInstance<RewardDataSO>();
                data.SetUpData(item.Key, item.Value);

                AssetDatabase.CreateAsset(data, GetPath(item.Key));

                EditorUtility.SetDirty(data);

            }

            var settings = AddressableAssetSettingsDefaultObject.Settings;
            if (settings != null)
            {
                AddressableAssetGroup targetGroup = settings.FindGroup("Reward");
                if (targetGroup == null)
                {
                    targetGroup = settings.CreateGroup("Reward", false, false, false, null, typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
                }
                AddressableAssetEntry entry =
                    settings.CreateOrMoveEntry(AssetDatabase.AssetPathToGUID(GetPath(data.RewardDataID)), targetGroup);
                entry.address = data.name;

                settings.AddLabel("Reward", true);
                settings.AddLabel("PreLoad", true);
                entry.labels.Add("Reward");
                entry.labels.Add("PreLoad");

                settings.SetDirty(AddressableAssetSettings.ModificationEvent.EntryMoved, entry, true);
                AssetDatabase.SaveAssets();
            }

        }

        _parsingLabel.text = "변환 완료";

    }


    private RewardData CreateRewardData(string[] rewardData)
    {

        return new RewardData
        {

            Percentage = float.Parse(rewardData[1]),
            Type = GetRewardType(rewardData[2]),
            Value = int.Parse(rewardData[3])

        };

    }

    private ERewardType GetRewardType(string type)
    {

        return type switch
        {

            "코인" => ERewardType.Coin,
            "아이템" => ERewardType.Item,
            _ => ERewardType.Coin,

        };

    }

}