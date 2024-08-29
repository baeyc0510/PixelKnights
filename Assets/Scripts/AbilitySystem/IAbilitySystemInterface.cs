/*
 * Class: IAbilitySystemInterface
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: 캐릭터가 AbilitySystem을 사용하기 위해 상속받아야 하는 인터페이스
 */

namespace AbilitySystem
{
    public interface IAbilitySystemInterface
    {
        public AbilitySystemComponent GetAbilitySystemComponent();
        public AttributeSetComponent GetAttributeSet();
    }
}