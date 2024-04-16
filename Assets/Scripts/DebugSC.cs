using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugSC : MonoBehaviour
{

    private void Update()
    {

        if (Input.GetKeyDown(KeyCode.Escape))
        {

            Managers.QuestManager.ReceiveQuest("Test");

        }

        if (Input.GetKeyDown(KeyCode.V))
        {

            Managers.QuestManager.AddProgress("Test", 1f);

        }

    }

}
