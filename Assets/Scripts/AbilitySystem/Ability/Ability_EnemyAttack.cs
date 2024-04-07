/*
 * Class: Ability_EnemyAttack
 * Author: Yuchan Bae
 * Created: 2024년 4월 7일 일요일
 * Description: (Write DESCRIPTION)
 */

using Character;
using Controller.AI;
using Utils;

namespace AbilitySystem.Ability
{
    public class Ability_EnemyAttack : Ability_Attack
    {
        protected override void OnActivateAbility()
        {
            AIController _controller =  OwnerCharacter.GetController<AIController>();
           _controller?.FacingToTarget();
            
            OwnerCharacter.PlayAnimation("Attack1");
            WaitEvent("Attack",(@event =>
            {
                Attack();
            }));

            this.WaitSeconds(OwnerCharacter.GetAnimationLength("Attack1"), (() =>
            {
                if (_controller != null)
                {
                    _controller.CharacterState = ECharacterState.Idle;    
                }
                EndAbility();
            }));
        }
    }
}