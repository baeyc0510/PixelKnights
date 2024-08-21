/*
 * Class: GameplayTag
 * Author: Yuchan Bae
 * Created: 2024년 4월 3일 수요일
 * Description: GameplayTag의 Base 클래스
 */

using System.Collections.Generic;
using Utils.GameplayTags;

public class GameplayTag
{
    public GameplayTag()
    {
        
    }
    private EGameplayTag _enumType = EGameplayTag.None;
    private GameplayTag _parentTag = null;
    private HashSet<EGameplayTag> _parentsEnum = new HashSet<EGameplayTag>();
    private HashSet<EGameplayTag> _childsEnum = new HashSet<EGameplayTag>();

    public HashSet<EGameplayTag> Childs => _childsEnum;
    public GameplayTag ParentTag
    {
        get { return _parentTag; }
    }
    public EGameplayTag EnumType
    {
        get { return _enumType; }
    }

    public void Init(EGameplayTag enumType, GameplayTag parentTag)
    {
        _enumType = enumType;
        _parentTag = parentTag;

        GameplayTag currentParent = ParentTag;
        
        while (currentParent != null&& currentParent.EnumType != EGameplayTag.None)
        {
            _parentsEnum.Add(currentParent.EnumType);
            currentParent.Childs.Add(_enumType);
            currentParent = currentParent.ParentTag;
        }
    }
    
    // 내가 other 태그와 일치하거나 other 태그의 자손 태그인 경우 true 반환
    public bool MatachesTag(GameplayTag other)
    {
        if (other == null || other == Managers.GameplayTags.FromEnum(EGameplayTag.None))
        {
            return false; 
        }

        if (_parentsEnum.Contains(other.EnumType))
        {
            return true;
        }
        
        return false;
    }

    // other 태그와 정확히 일치할 경우 true 반환
    public bool MatchesExact(GameplayTag other)
    {
        return EnumType == other.EnumType;
    }

    public HashSet<EGameplayTag> GetParents()
    {
        return _parentsEnum;
    }
    public void GetParents(ICollection<EGameplayTag> container)
    {
        EGameplayTag memberTag = EnumType;
        GameplayTag parentTag = ParentTag;
        
        while (memberTag != EGameplayTag.None)
        {
            container.Add(memberTag);
            memberTag = parentTag.EnumType;
            parentTag = parentTag.ParentTag;
        }
    }
}
