/*
 * Class: StageBase
 * Author: Yuchan Bae
 * Created: 2024년 4월 30일 화요일
 * Description: (Write DESCRIPTION)
 */

using Sound;
using System;
using UnityEngine;

namespace Stages
{
    public class StageBase : SceneObject
    {
        [field:SerializeField] public int StageId { get; protected set; }= -1;
        public string StageName = String.Empty;
        
        public Collider2D CameraConfinerShape;
        [SerializeField] private AudioClip _stageBGM;
        protected override void Awake()
        {
            base.Awake();
            Managers.Gameplay.RegisterStage(this);
        }

        protected override void Start()
        {
            OnStageEnable();
        }
        public virtual void OnStageEnable()
        {
            if (_stageBGM != null)
            {
                Managers.SoundManager?.PlaySound(_stageBGM,ESoundType.BGM,String.Empty,true);
            }
        }
    }
}