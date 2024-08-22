/*
 * Class: OgreController
 * Author: Yuchan Bae
 * Created: 2024년 8월 21일 수요일
 * Description: (Write DESCRIPTION)
 */

using Character;
using UnityEngine;

namespace Controller.AI
{
    public class OgreController : BossAIController
    {
        [SerializeField] private float _slamPeriodPercent = 20.0f;
        [SerializeField] private float _swingPeriodPercent = 25.0f;
        
        private float _nextSlamThreshold;
        private float _nextSwingThreshold;
        
        protected override void Start()
        {
            base.Start();
            Debug.Log($"{gameObject.name} Start Game");
            _nextSlamThreshold = ControlledCharacter.MaxHealth - (ControlledCharacter.MaxHealth * _slamPeriodPercent / 100.0f);
            _nextSwingThreshold = ControlledCharacter.MaxHealth - (ControlledCharacter.MaxHealth * _swingPeriodPercent / 100.0f);
        }

        protected override void DoAttack()
        {
            if (CharacterASC.HasTag(EGameplayTag.Ability_Active_Attack))
            {
                return;
            }

            if (CharacterASC.HasTag(EGameplayTag.Ability_Active_Attack_Strong))
            {
                Debug.Log("Something wrong");
            }
            
            if (ControlledCharacter.CurrentHealth <= _nextSwingThreshold)
            {
                // Swing
                if (CharacterASC.TryActivateAbilityByTag(EGameplayTag.Ability_Active_Attack_Ultimate))
                {
                    _nextSwingThreshold -= (ControlledCharacter.MaxHealth * _swingPeriodPercent / 100.0f);
                    return;
                }
            }

            if (ControlledCharacter.CurrentHealth <= _nextSlamThreshold)
            {
                // Slam
                if (CharacterASC.TryActivateAbilityByTag(EGameplayTag.Ability_Active_Attack_Strong))
                {
                    _nextSlamThreshold -= (ControlledCharacter.MaxHealth * _slamPeriodPercent / 100.0f);
                    return;
                }
            }
            
            // 기본 공격
            if (!CharacterASC.TryActivateAbilityByTag(EGameplayTag.Ability_Active_Attack_Weak))
            {
                CharacterState = ECharacterState.Idle;
            }
        }
    }
}