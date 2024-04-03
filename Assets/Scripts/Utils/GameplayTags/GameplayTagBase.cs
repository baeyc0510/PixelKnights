/*
 * Class: GameplayTagGeneratorBase
 * Author: Yuchan Bae
 * Created: 2024년 4월 3일 수요일
 * Description: GameplayTag의 Base 클래스
 */

using System.Collections.Generic;
using UnityEngine;


public class GameplayTagBase
{
    public GameplayTagBase ParentTag = null;

    // 내가 other 태그와 일치하거나 other 태그의 자손 태그인 경우 true 반환
    public bool MatachesTag(GameplayTagBase other)
    {
        if (other == this)
        {
            return true;
        }
        
        GameplayTagBase parent = ParentTag;
        do
        {
            // 내가 other의 자손 Tag인 경우 true 반환
            if (other == parent)
            {
                return true;
            }
            parent = parent.ParentTag;
        } while (parent != null);
        
        
        return false;
    }

    // other 태그와 정확히 일치할 경우 true 반환
    public bool MatchesExact(GameplayTagBase other)
    {
        return this == other;
    }
}
