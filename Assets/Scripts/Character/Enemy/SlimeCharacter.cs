/*
 * Class: SlimeCharacter
 * Author: Yuchan Bae
 * Created: 2024년 3월 29일 금요일
 * Description: 슬라임 캐릭터 클래스
 */

using AbilitySystem;
using UI;
using UnityEngine;

namespace Character
{
    public class SlimeCharacter : EnemyBase
    { 
        public void Jump()
        {
            ASC.ActivateAbility(new AbilitySpec("Jump"));
        }
    }
}
