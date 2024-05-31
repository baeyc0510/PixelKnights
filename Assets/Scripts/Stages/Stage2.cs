/*
 * Class: Stage2
 * Author: Yuchan Bae
 * Created: 2024년 5월 13일 월요일
 * Description: Stage2
 */

using Character;
using Character.Enemy;
using Controller.AI;
using Props;
using System;
using UnityEngine;
using Utils;

namespace Stages
{
    public class Stage2 : StageBase
    {
        [SerializeField] private TriggerArea _bossEnterArea;
        [SerializeField] private EnemyBase _bossCharacter;
        private bool _entered;


        protected override bool Initialize()
        {
            base.Initialize();
            StageId = 2;
            return true;
        }

        protected override void Start()
        {
            base.Start();
            if (_bossEnterArea != null)
            {
                _bossEnterArea.OnTriggerEnter += OnEnterBossArea;
            }

            if (_bossCharacter != null)
            {
                _bossCharacter.gameObject.SetActive(false);
            }
        }

        private void OnEnterBossArea(Collider2D other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }
            
            if (_bossCharacter != null && !_entered)
            {
                _bossCharacter.gameObject.SetActive(true);
                if (_bossCharacter.gameObject.TryGetComponent<BossAIController>(out var controller))
                {
                    controller.CanTick = true;
                    controller.CharacterState = ECharacterState.None;
                    controller.ControlledCharacter.PlayAnimation("Intro");
                    this.WaitSeconds(controller.ControlledCharacter.GetAnimationLength("Intro"),
                        () => { controller.CharacterState = ECharacterState.Idle;});
                }
                _entered = true;
            }
        }
    }
}