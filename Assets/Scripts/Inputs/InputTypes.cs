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
        None,
        Move,
        MoveLeft,
        MoveRight,
        Jump,
        Attack1,
        Attack2,
        Inventory,
        Status,
        Equipments,
        Test
    }
}