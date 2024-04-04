using Character;

namespace AbilitySystem
{
    public interface IAbilitySystemInterface
    {
        public abstract AbilitySystemComponent GetAbilitySystemComponent();
        protected abstract void InitAbilitySystemComponent(CharacterBase ownerCharacter);
    }
}