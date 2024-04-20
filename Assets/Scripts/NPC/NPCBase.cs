/*
* Class: NPCBase
* Author: 최대원
* Created: 2024년 4월 19일 금요일
* Description: NPC의 기반이 되는 클래스
*/

using AbilitySystem.Ability;
using Interaction;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class NPCBase : MonoBehaviour, IInteratcionAble
{
    public abstract void Interaction(Ability_Interaction interactionAbility);

}