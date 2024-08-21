/*
 * Class: AbilityInputConfig
 * Author: Yuchan Bae
 * Created: 2024년 4월 19일 금요일
 * Description: 인풋시스템의 Action과 인풋 이벤트를 매핑하기 위한 Data Types
 */

namespace Inputs
{
    public enum EInputAction
    {
        None = 0,
        Move = 1,
        MoveLeft = 2,
        MoveRight = 3,
        Jump = 4,
        Attack1 = 5,
        Attack2 = 6,
        Inventory = 7,
        Status = 8,
        Equipments = 9,
        PickUpItem = 10,
        Interact = 11,
        Skill1 = 12,
        Skill2 = 13,
        Skill3 = 14,
        Pause = 15,
        CancelAbility = 16,
        QuestList = 17,
        UsePortal = 18,
        Console = 990,
        Test = 999,
    }
}