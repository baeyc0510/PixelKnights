/*
 * Class: PlayScene
 * Author: Yuchan Bae
 * Created: 2024년 5월 31일 금요일
 * Description: (Write DESCRIPTION)
 */

using Stages;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

namespace Scene
{
    public class PlayScene : MonoBehaviour
    {
        private List<StageBase> _stages;

        private IEnumerator Start()
        {
            _stages = Managers.Gameplay.GetStages();
            foreach (var stage in _stages)
            {
                if (stage.StageId != Managers.SaveManager.PlayerSaveData.CurrentStage)
                {
                    stage.gameObject.SetActive(false);    
                }
            }

            yield return null;

            var player = Managers.Gameplay.GetPlayer();

            if (Managers.SaveManager.PlayerSaveData.PlayerPos != Vector3.zero)
            {

                player.transform.position = Managers.SaveManager.PlayerSaveData.PlayerPos;

            }

            var curStage = Managers.SaveManager.PlayerSaveData.CurrentStage;
            var stages = UnityEngine.Object.FindObjectsOfType<StageBase>(true).ToList();

            var target = stages.Find(x => x.StageId == curStage);

            Managers.Gameplay.ChangeStage(target);
        }
    }
}