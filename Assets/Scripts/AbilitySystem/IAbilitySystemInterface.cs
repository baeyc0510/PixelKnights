/*
 * Class: AbilitySystemComponent
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: 캐릭터가 AbilitySystemComponent를 사용하기 위해 상속받아야 하는 인터페이스
 */
using Character;

namespace AbilitySystem
{
    public interface IAbilitySystemInterface
    {
        public abstract AbilitySystemComponent GetAbilitySystemComponent();
        /// <summary>
        /// ASC의 Init함수를 호출하여 초기화해야 한다.
        /// </summary>
        /// <param name="ownerCharacter">Owner character of ASC</param>
        public abstract void InitAbilitySystemComponent(CharacterBase ownerCharacter);
        public abstract AttributeSet GetAttributeSet();
    }
}