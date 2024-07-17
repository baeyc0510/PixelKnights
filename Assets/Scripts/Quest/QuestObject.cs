using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuestObject : MonoBehaviour
{

    [SerializeField] private int _checkQuestId;


    private void LateUpdate()
    {

        if (Managers.QuestManager.CheckClear(_checkQuestId))
        {

            gameObject.SetActive(false);

        }

    }

}
