/*
 * Class: IEnemyInterface
 * Author: Yuchan Bae
 * Created: 2024년 4월 1일 월요일
 * Description: 적대 NPC와의 상호작용을 위한 인터페이스
 */
namespace Interaction
{
    public interface IEnemyInterface
    {
        /// <summary>
        /// Enemy사망시 드랍되는 골드의 양을 반환
        /// </summary>
        /// <returns>골드의 양</returns>
        public abstract int GetDropGold();
    }
}