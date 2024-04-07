
namespace Utils.GameplayTags
{
    using System.Collections.Generic;
    public class GameplayTags
    {
        private static Dictionary<EGameplayTag, GameplayTag> _enumToTagMap = new Dictionary<EGameplayTag, GameplayTag>();
    
        public static GameplayTag FromEnum(EGameplayTag enumValue)
        {
            return _enumToTagMap[enumValue];
        }
        private static GameplayTag _EmptyTag = new GameplayTag();
        public static GameplayTag EmptyTag => _EmptyTag;

        private static GameplayTag _Ability = new GameplayTag();
        public static GameplayTag Ability => _Ability;

        private static GameplayTag _Ability_Active = new GameplayTag();
        public static GameplayTag Ability_Active => _Ability_Active;

        private static GameplayTag _Ability_Active_Attack = new GameplayTag();
        public static GameplayTag Ability_Active_Attack => _Ability_Active_Attack;

        private static GameplayTag _Ability_Active_Attack_Melee = new GameplayTag();
        public static GameplayTag Ability_Active_Attack_Melee => _Ability_Active_Attack_Melee;

        private static GameplayTag _Ability_Active_Hurt = new GameplayTag();
        public static GameplayTag Ability_Active_Hurt => _Ability_Active_Hurt;

        private static GameplayTag _Ability_Die = new GameplayTag();
        public static GameplayTag Ability_Die => _Ability_Die;

        private static GameplayTag _Ability_Movement = new GameplayTag();
        public static GameplayTag Ability_Movement => _Ability_Movement;

        private static GameplayTag _Ability_Movement_Jump = new GameplayTag();
        public static GameplayTag Ability_Movement_Jump => _Ability_Movement_Jump;

        private static GameplayTag _Ability_Movement_Move = new GameplayTag();
        public static GameplayTag Ability_Movement_Move => _Ability_Movement_Move;


        static GameplayTags()
        {
            EmptyTag.Init(EGameplayTag.None,null);
            Ability.Init(EGameplayTag.Ability,EmptyTag);
            Ability_Active.Init(EGameplayTag.Ability_Active,Ability);
            Ability_Active_Attack.Init(EGameplayTag.Ability_Active_Attack,Ability_Active);
            Ability_Active_Attack_Melee.Init(EGameplayTag.Ability_Active_Attack_Melee,Ability_Active_Attack);
            Ability_Active_Hurt.Init(EGameplayTag.Ability_Active_Hurt,Ability_Active);
            Ability_Die.Init(EGameplayTag.Ability_Die,Ability);
            Ability_Movement.Init(EGameplayTag.Ability_Movement,Ability);
            Ability_Movement_Jump.Init(EGameplayTag.Ability_Movement_Jump,Ability_Movement);
            Ability_Movement_Move.Init(EGameplayTag.Ability_Movement_Move,Ability_Movement);
            _enumToTagMap.Add(EGameplayTag.None, EmptyTag);
            _enumToTagMap.Add(EGameplayTag.Ability, Ability);
            _enumToTagMap.Add(EGameplayTag.Ability_Active, Ability_Active);
            _enumToTagMap.Add(EGameplayTag.Ability_Active_Attack, Ability_Active_Attack);
            _enumToTagMap.Add(EGameplayTag.Ability_Active_Attack_Melee, Ability_Active_Attack_Melee);
            _enumToTagMap.Add(EGameplayTag.Ability_Active_Hurt, Ability_Active_Hurt);
            _enumToTagMap.Add(EGameplayTag.Ability_Die, Ability_Die);
            _enumToTagMap.Add(EGameplayTag.Ability_Movement, Ability_Movement);
            _enumToTagMap.Add(EGameplayTag.Ability_Movement_Jump, Ability_Movement_Jump);
            _enumToTagMap.Add(EGameplayTag.Ability_Movement_Move, Ability_Movement_Move);

        }
    }
}
public enum EGameplayTag
{
    None,
    Ability,
    Ability_Active,
    Ability_Active_Attack,
    Ability_Active_Attack_Melee,
    Ability_Active_Hurt,
    Ability_Die,
    Ability_Movement,
    Ability_Movement_Jump,
    Ability_Movement_Move,
}

