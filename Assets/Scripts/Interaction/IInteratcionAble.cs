/*
* Class: IInteratcionAble
* Author: 최대원
* Created: 2024년 4월 19일 금요일
* Description: 상호작용 어빌리티로 상호작용이 가능함을 나타내는 인터페이스
*/

using AbilitySystem.Ability;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IInteratcionAble
{

    /// <summary>
    /// 상호작용
    /// </summary>
    /// <param name="interactionAbility"></param>
    public void Interaction(Ability_Interaction interactionAbility);

}
