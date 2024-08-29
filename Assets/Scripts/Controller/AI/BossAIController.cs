/*
 * Class: BossAIController
 * Author: Yuchan Bae
 * Created: 2024년 5월 13일 월요일
 * Description: 보스 AI Controller
 */

using Character;
using GameplayTagSystem;
using System.Collections;
using UnityEngine;
using Utils;

namespace Controller.AI
{
    public class BossAIController : AIController
    {
        protected override IEnumerator CoUpdateAI()
        {
            return base.CoUpdateAI();
        }
        

        protected override void Start()
        {
            base.Start();

            CharacterASC.BlockAbilityTag(GameplayTags.Ability);
        }

        public void StartIntro()
        {
            CharacterState = ECharacterState.Intro;
            DoIntro();
        }

        protected override void DoIntro()
        {
            if (!ControlledCharacter.IsAnimPlaying("Intro"))
            {
                ControlledCharacter.PlayAnimation("Intro");
                this.WaitSeconds(ControlledCharacter.GetAnimationLength("Intro"), () =>
                {
                    CharacterState = ECharacterState.Idle;
                    CharacterASC.EnableAbilityTag(GameplayTags.Ability);
                });
            }
        }
    }
}