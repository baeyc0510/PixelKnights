/*
 * Class: PlayScene
 * Author: Yuchan Bae
 * Created: 2024년 5월 31일 금요일
 * Description: (Write DESCRIPTION)
 */

using Stages;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Scene
{
    public class PlayScene : MonoBehaviour
    {
        private List<StageBase> _stages;

        private void Start()
        {
            _stages = Managers.Gameplay.GetStages();
            foreach (var stage in _stages)
            {
                if (stage.StageId != 0)
                {
                    stage.gameObject.SetActive(false);    
                }
            }
        }
    }
}