using Character;

namespace AbilitySystem
{
    public interface IAbilitySystemInterface
    {
        public abstract AbilitySystemComponent GetAbilitySystemComponent();
        public abstract void InitAbilitySystemComponent(CharacterBase ownerCharacter);
        public abstract AttributeSet GetAttributeSet();
    }
}