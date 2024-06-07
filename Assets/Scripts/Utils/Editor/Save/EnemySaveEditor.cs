using Character.Enemy;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

[CustomEditor(typeof(EnemySaveController))]
public class EnemySaveEditor : Editor
{

    public override void OnInspectorGUI()
    {

        base.OnInspectorGUI();

        if (GUILayout.Button("Find"))
        {

            var t = target as EnemySaveController;

            foreach(var item in FindObjectsOfType<EnemyBase>())
            {

                if (t.Datas == null) t.Datas = new();
                t.Datas.Add(new EnemyData { Id = t.Datas.Count + 1, Obj = item.gameObject });

            }

        }

    }

}
