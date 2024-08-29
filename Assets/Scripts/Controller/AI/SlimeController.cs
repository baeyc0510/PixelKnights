/*
 * Class: SlimeController
 * Author: Yuchan Bae
 * Created: 2024년 3월 29일 금요일
 * Description: 슬라임 AI 클래스
 */

using Character;
using GameplayTagSystem;

namespace Controller.AI
{
    public class SlimeController : AIController
    {
        protected override void DoMove()
        {
            // 슬라임은 지면에 있을 때만 움직임 활성화 시작 가능
            if (CharacterASC.HasTag(GameplayTags.Ability_Movement) || !Character.IsGrounded)
            {
                return;
            }

            if (!CharacterASC.TryActivateAbilityByTag(GameplayTags.Ability_Movement_Move))
            {
                CharacterState = ECharacterState.Idle;
            }
        }
    }
}
