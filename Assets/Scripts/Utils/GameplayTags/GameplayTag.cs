/*
 * Class: GameplayTag
 * Author: Yuchan Bae
 * Created: 2024년 4월 3일 수요일
 * Description: GameplayTag의 Base 클래스
 */

using System;
using System.Collections.Generic;
using UnityEngine;
using Utils.GameplayTags;

[System.Serializable]
public class GameplayTag : UnityEngine.Object
{
    private EGameplayTag _enumType = EGameplayTag.None;
    private GameplayTag _parentTag = GameplayTags.EmptyTag;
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
    }
    
    // 내가 other 태그와 일치하거나 other 태그의 자손 태그인 경우 true 반환
    public bool MatachesTag(GameplayTag other)
    {
        if (other == null || other == GameplayTags.EmptyTag)
        {
            return false; 
        }
        
        if (other == this)
        {
            return true;
        }
        
        GameplayTag parent = ParentTag;
        do
        {
            // 내가 other의 자손 Tag인 경우 true 반환
            if (other == parent)
            {
                return true;
            }
            parent = parent.ParentTag;
        } while (parent != GameplayTags.EmptyTag);
        
        
        return false;
    }

    // other 태그와 정확히 일치할 경우 true 반환
    public bool MatchesExact(GameplayTag other)
    {
        return this == other;
    }
}
