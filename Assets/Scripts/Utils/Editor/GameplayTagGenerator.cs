using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

[CustomEditor(typeof(GameplayTagBase))]
public class GameplayTagGenerator : Editor
{
    private SerializedProperty _prop;

    private void OnEnable()
    {
        _prop = serializedObject.FindProperty("Tags");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        
        base.OnInspectorGUI();
        
        List<string> tags = new List<string>();
        
        if (_prop.isArray)
        {
            for (int i = 0; i < _prop.arraySize; ++i)
            {
                SerializedProperty element = _prop.GetArrayElementAtIndex(i);
                tags.Add(element.stringValue);
            }
        }

        if (GUILayout.Button("Apply"))
        {
            Generate(tags);
        }
    }

    private void Generate(List<string> tags)
    {
        string scriptContent = "public enum GameplayTags\n{\n    " + string.Join(",\n    ",tags) + "\n}";
        
        string scriptPath = "Assets/Scripts/Utils/GameplayTags/GameplayTags.cs";
        //Write some text to the test.txt file
        StreamWriter writer = new StreamWriter(scriptPath, false);
        writer.WriteLine(scriptContent);
        writer.Close();
        //Re-import the file to update the reference in the editor
        AssetDatabase.ImportAsset(scriptPath); 
    }
}