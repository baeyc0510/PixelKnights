using Interaction;

namespace Character
{
    public class EnemyBase : CharacterBase, IEnemyInterface
    {
        // 사망시 드랍하는 골드 양
        public int DropGoldAmount = 0;
        
        public int GetDropGold()
        {
            return DropGoldAmount;
        }
    }
}