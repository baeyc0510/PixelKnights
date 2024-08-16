/*
 * Class: AssetPrefixAdder
 * Author: Yuchan Bae
 * Created: 2024년 8월 13일 화요일
 * Description: (Write DESCRIPTION)
 */

using UnityEditor;
using UnityEngine;

namespace Utils.Editor
{
    public class AssetPrefixAdder : EditorWindow
    {
        private string prefix = "Prefix_";

        [MenuItem("Tools/Asset Prefix Adder")]
        public static void ShowWindow()
        {
            GetWindow<AssetPrefixAdder>("Asset Prefix Adder");
        }

        void OnGUI()
        {
            GUILayout.Label("Add Prefix to Selected Assets", EditorStyles.boldLabel);
            prefix = EditorGUILayout.TextField("Prefix", prefix);

            if (GUILayout.Button("Add Prefix"))
            {
                AddPrefixToSelectedAssets();
            }
        }

        private void AddPrefixToSelectedAssets()
        {
            var selectedAssets = Selection.objects;

            foreach (var asset in selectedAssets)
            {
                string assetPath = AssetDatabase.GetAssetPath(asset);
                string assetName = System.IO.Path.GetFileNameWithoutExtension(assetPath);
                string assetExtension = System.IO.Path.GetExtension(assetPath);
                string directory = System.IO.Path.GetDirectoryName(assetPath);

                if (!assetName.StartsWith(prefix))
                {
                    string newAssetName = prefix + assetName + assetExtension;
                    AssetDatabase.RenameAsset(assetPath, newAssetName);
                    UnityEngine.Debug.Log($"Renamed {assetName} to {newAssetName}");
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }
}
