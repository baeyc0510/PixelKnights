/*
 * Class: Ability_Resurrection
 * Author: Yuchan Bae
 * Created: 2024년 4월 18일 목요일
 * Description: (Write DESCRIPTION)
 */

using UnityEngine;
using Utils.GameplayTags;
using VFX;

namespace AbilitySystem.Ability
{
    public class Ability_Resurrection : AbilityBase
    {
        public GameObject ResurrectionVFX;
        private AttributeSet _characterAttributes = null;
        private Attribute CharacterHealthAttribute = null;
        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
            _characterAttributes = OwnerCharacter.GetAttributeSet();
            CharacterHealthAttribute = _characterAttributes.GetAttribute(EAttributeDef.Health);
            CharacterHealthAttribute.OnAttributeValueChanged += OnCharacterHealthChanged;
        }

        protected override void OnEndAbility()
        {
            base.OnEndAbility();
            CharacterHealthAttribute.OnAttributeValueChanged -= OnCharacterHealthChanged;
        }

        private void OnCharacterHealthChanged(float oldValue, float newValue)
        {
            if (newValue < 0.000001f && ActivationInfo?.CoolTimeRemaining < 0.000001f)
            {
                _characterAttributes.Health = _characterAttributes.MaxHealth * 0.5f;
                GameplayTagContainer container = new GameplayTagContainer();
                container.AddTag(EGameplayTag.Ability_Die);
                OwnerASC.CancelAbilityByTag(container);
                VFXComponent vfx = GameplayLibrary.SpawnVFX(ResurrectionVFX, OwnerCharacter.transform);
                vfx?.Activate(true);
                
                ActivationInfo.UpdateActivateTime();
            }
        }
    }
}