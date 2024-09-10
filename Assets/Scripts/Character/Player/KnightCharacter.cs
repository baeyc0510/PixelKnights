/*
 * Class: Knight
 * Author: Yuchan Bae
 * Created: 2024년 3월 29일 금요일
 * Description: 기사(Knight) 캐릭터 클래스
 */

using AbilitySystem;
using Controller;

namespace Character.Player
{
    public class KnightCharacter : PlayerBase
    {
        protected override void Start()
        {
            base.Start();
            var controller = CharacterController as PlayerController;
            controller.OnInitASC();
        }
    }
}
