/*
 * Class: EnemyBase
 * Author: Yuchan Bae
 * Created: 2024년 3월 29일 금요일
 * Description: 모든 적대 캐릭터의 Base 클래스
 */

using System.Collections.Generic;
using AbilitySystem;
using Interaction;
using UnityEngine;

namespace Character
{
    public class EnemyBase : CharacterBase, IEnemyInterface
    {
        // 사망시 드랍하는 골드 양
        public int DropGoldAmount = 0;
        
        // ~Begin EnemyInterface
        public int GetDropGold()
        {
            return DropGoldAmount;
        }
        // ~End EnemyInterface
    }
}