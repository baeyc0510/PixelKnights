/*
 * Class: TlantController
 * Author: Yuchan Bae
 * Created: 2024년 6월 1일 토요일
 * Description: Tlant 캐릭터의 컨트롤러, Tlant는 Sleep,Idle,Attack,Die의 4가지 상태를 가짐.
 */

using Character;
using GameplayTagSystem;
using System.Collections;
using UnityEngine;
using Utils;

namespace Controller.AI
{
    public class TlantController : AIController
    {
        private bool _isOpened = false;
        protected override IEnumerator CoUpdateAI()
        {
            while (true)
            {
                switch (CharacterState)
                {
                    case ECharacterState.Sleep :
                        DoSleep();
                        break;
                    case ECharacterState.Idle :
                        DoIdle();
                        break;
                    case ECharacterState.Attack :
                        DoAttack();
                        break;
                    case ECharacterState.Die :
                        DoDie();
                        break;
                    default: 
                        CharacterState = ECharacterState.Idle;
                        break;
                }

                if (TickRate > 0)
                {
                    yield return new WaitForSeconds(TickRate);
                }
                else
                {
                    yield return null;
                }
            }
        }
        protected override void Init()
        {
            base.Init();
            CharacterState = ECharacterState.Sleep;
        }

        protected override void Start()
        {
            base.Start();
            Character.PlayAnimation("Waiting");
        }

        private void DoSleep()
        {
            // 플레이어가 공격 범위 안에 들어오면 Open 재생
            if (!_isOpened)
            {
                Character.PlayAnimation("Waiting");
                healthBarCanvas?.gameObject.SetActive(false);
                
                if (IsCloseToAttack())
                {
                    _isOpened = true;
                    Character.PlayAnimation("Open");
                    this.WaitSeconds(Character.GetAnimationLength("Open"), (() =>
                    {
                        CharacterState = ECharacterState.Idle;
                        healthBarCanvas?.gameObject.SetActive(_isOpened);
                    }));
                }
            }
        }

        protected override void DoIdle()
        {
            if (!_isOpened)
            {
                CharacterState = ECharacterState.Sleep;
                return;
            }
         
            if (ControlledCharacter.CurrentHealth > 0.000001f &&!CharacterASC.HasTag(GameplayTags.Ability_Active_Hurt))
            {
                Character.PlayAnimation("Idle");
            }
            
            FacingToTarget();
            
            if (IsCloseToAttack())
            {
                CharacterState = ECharacterState.Attack;
                return;
            }
        }
        
        
    }
}