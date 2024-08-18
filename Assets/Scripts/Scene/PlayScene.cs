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
using UnityEngine.Playables;
using UnityEngine.Rendering;
using Utils;

namespace Scene
{
    public class PlayScene : SceneBase
    {
        [SerializeField] private Volume _volume;

        private List<StageBase> _stages;
        private PlayableDirector _director;
        private void Awake()
        {
            _director = gameObject.AddOrGetComponent<PlayableDirector>();
            Managers.Gameplay.SetDirector(_director);
        }

        public void SetVolume(float v)
        {
            _volume.weight = v;
        }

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
        }
    }
}