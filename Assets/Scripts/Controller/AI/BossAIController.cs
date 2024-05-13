/*
 * Class: BossAIController
 * Author: Yuchan Bae
 * Created: 2024년 5월 13일 월요일
 * Description: 보스 AI Controller
 */

using Character;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Utils;

namespace Controller.AI
{
    public class BossAIController : AIController
    {
        protected override void Start()
        {
            base.Start();

            CharacterASC.BlockAbilityTag(EGameplayTag.Ability);
        }

        protected override void DoIntro()
        {
            base.DoIntro();

            if (ControlledCharacter.IsAnimPlaying("Intro"))
            {
                return;
            }
            
            ControlledCharacter.PlayAnimation("Intro");
            this.WaitSeconds(ControlledCharacter.GetAnimationLength("Intro"), () =>
            {
                CharacterState = ECharacterState.Idle;
            });
        }

        private void Update()
        {
            Debug.Log(ControlledCharacter.GetAnimationLength("Intro"));
        }
    }
}