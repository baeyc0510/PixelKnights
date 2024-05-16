using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuestDebug : MonoBehaviour
{

    private void Update()
    {

        if (Input.GetKeyDown(KeyCode.Q))
        {

            Managers.QuestManager.ReceiveQuest(0);

        }
        else if (Input.GetKeyDown(KeyCode.W))
        {

            Managers.QuestManager.SetProgress(0, 100);

        }
        else if(Input.GetKeyDown(KeyCode.E))
        {

            Managers.QuestManager.ClearQuest(0);

        }

    }

}
