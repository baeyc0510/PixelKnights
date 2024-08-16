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
using UnityEngine.Rendering;

namespace Scene
{
    public class PlayScene : SceneBase
    {
        [SerializeField] private Volume _volume;

        private List<StageBase> _stages;

        public void SetVolume(float v)
        {

            _volume.weight = v;

        }
        //
        // public IEnumerator BlinkCo()
        // {
        //
        //     var w = new Color(0, 0, 0, 0.7f);
        //     var b = new Color(0, 0, 0, 0);
        //
        //     float per = 0;
        //
        //     _blinkRenderer.color = w;
        //
        //     while (per < 1)
        //     {
        //
        //         per += Time.deltaTime * 2.5f;
        //         _blinkRenderer.color = Color.Lerp(w, b, per);
        //         yield return null;
        //
        //     }
        //
        // }

        private IEnumerator Start()
        {
            _stages = Managers.Gameplay.GetStages();
            if (Managers.Gameplay.GetCurrentStage() == null)
            {
                Managers.Gameplay.ChangeStage(_stages[0]);
            }
            foreach (var stage in _stages)
            {
                if (stage.StageId != Managers.Gameplay.GetCurrentStage().StageId)
                {
                    stage.gameObject.SetActive(false);    
                }
            }

            yield return null;

            var player = Managers.Gameplay.GetPlayer();

            // if (Managers.SaveManager.PlayerSaveData.PlayerPos != Vector3.zero)
            // {
            //
            //     player.transform.position = Managers.SaveManager.PlayerSaveData.PlayerPos + Vector3.up;
            //
            // }
            //
            // var curStage = Managers.SaveManager.PlayerSaveData.CurrentStage;
            var stages = UnityEngine.Object.FindObjectsOfType<StageBase>(true).ToList();
            //
            // var target = stages.Find(x => x.StageId == curStage);
            //
            // Managers.Gameplay.ChangeStage(target, Vector3.zero);
        }
    }
}