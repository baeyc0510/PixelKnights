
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

        private static GameplayTag _Ability_Active_Attack_Relay = new GameplayTag();
        public static GameplayTag Ability_Active_Attack_Relay => _Ability_Active_Attack_Relay;

        private static GameplayTag _Ability_Active_Attack_Strong = new GameplayTag();
        public static GameplayTag Ability_Active_Attack_Strong => _Ability_Active_Attack_Strong;

        private static GameplayTag _Ability_Active_Attack_Ultimate = new GameplayTag();
        public static GameplayTag Ability_Active_Attack_Ultimate => _Ability_Active_Attack_Ultimate;

        private static GameplayTag _Ability_Active_Attack_Weak = new GameplayTag();
        public static GameplayTag Ability_Active_Attack_Weak => _Ability_Active_Attack_Weak;

        private static GameplayTag _Ability_Active_Dash = new GameplayTag();
        public static GameplayTag Ability_Active_Dash => _Ability_Active_Dash;

        private static GameplayTag _Ability_Active_Guard = new GameplayTag();
        public static GameplayTag Ability_Active_Guard => _Ability_Active_Guard;

        private static GameplayTag _Ability_Active_Hurt = new GameplayTag();
        public static GameplayTag Ability_Active_Hurt => _Ability_Active_Hurt;

        private static GameplayTag _Ability_Active_PickUpItem = new GameplayTag();
        public static GameplayTag Ability_Active_PickUpItem => _Ability_Active_PickUpItem;

        private static GameplayTag _Ability_Debug = new GameplayTag();
        public static GameplayTag Ability_Debug => _Ability_Debug;

        private static GameplayTag _Ability_Debug_Console = new GameplayTag();
        public static GameplayTag Ability_Debug_Console => _Ability_Debug_Console;

        private static GameplayTag _Ability_Die = new GameplayTag();
        public static GameplayTag Ability_Die => _Ability_Die;

        private static GameplayTag _Ability_Interaction = new GameplayTag();
        public static GameplayTag Ability_Interaction => _Ability_Interaction;

        private static GameplayTag _Ability_Interaction_UsePortal = new GameplayTag();
        public static GameplayTag Ability_Interaction_UsePortal => _Ability_Interaction_UsePortal;

        private static GameplayTag _Ability_Movement = new GameplayTag();
        public static GameplayTag Ability_Movement => _Ability_Movement;

        private static GameplayTag _Ability_Movement_Jump = new GameplayTag();
        public static GameplayTag Ability_Movement_Jump => _Ability_Movement_Jump;

        private static GameplayTag _Ability_Movement_Move = new GameplayTag();
        public static GameplayTag Ability_Movement_Move => _Ability_Movement_Move;

        private static GameplayTag _Ability_Passive = new GameplayTag();
        public static GameplayTag Ability_Passive => _Ability_Passive;

        private static GameplayTag _Ability_Passive_Resurrection = new GameplayTag();
        public static GameplayTag Ability_Passive_Resurrection => _Ability_Passive_Resurrection;

        private static GameplayTag _Ability_Test = new GameplayTag();
        public static GameplayTag Ability_Test => _Ability_Test;

        private static GameplayTag _Event = new GameplayTag();
        public static GameplayTag Event => _Event;

        private static GameplayTag _Event_Camera = new GameplayTag();
        public static GameplayTag Event_Camera => _Event_Camera;

        private static GameplayTag _Event_Camera_MoveToTarget = new GameplayTag();
        public static GameplayTag Event_Camera_MoveToTarget => _Event_Camera_MoveToTarget;

        private static GameplayTag _Event_EquipItem = new GameplayTag();
        public static GameplayTag Event_EquipItem => _Event_EquipItem;


        static GameplayTags()
        {
            EmptyTag.Init(EGameplayTag.None,null);
            Ability.Init(EGameplayTag.Ability,EmptyTag);
            Ability_Active.Init(EGameplayTag.Ability_Active,Ability);
            Ability_Active_Attack.Init(EGameplayTag.Ability_Active_Attack,Ability_Active);
            Ability_Active_Attack_Relay.Init(EGameplayTag.Ability_Active_Attack_Relay,Ability_Active_Attack);
            Ability_Active_Attack_Strong.Init(EGameplayTag.Ability_Active_Attack_Strong,Ability_Active_Attack);
            Ability_Active_Attack_Ultimate.Init(EGameplayTag.Ability_Active_Attack_Ultimate,Ability_Active_Attack);
            Ability_Active_Attack_Weak.Init(EGameplayTag.Ability_Active_Attack_Weak,Ability_Active_Attack);
            Ability_Active_Dash.Init(EGameplayTag.Ability_Active_Dash,Ability_Active);
            Ability_Active_Guard.Init(EGameplayTag.Ability_Active_Guard,Ability_Active);
            Ability_Active_Hurt.Init(EGameplayTag.Ability_Active_Hurt,Ability_Active);
            Ability_Active_PickUpItem.Init(EGameplayTag.Ability_Active_PickUpItem,Ability_Active);
            Ability_Debug.Init(EGameplayTag.Ability_Debug,Ability);
            Ability_Debug_Console.Init(EGameplayTag.Ability_Debug_Console,Ability_Debug);
            Ability_Die.Init(EGameplayTag.Ability_Die,Ability);
            Ability_Interaction.Init(EGameplayTag.Ability_Interaction,Ability);
            Ability_Interaction_UsePortal.Init(EGameplayTag.Ability_Interaction_UsePortal,Ability_Interaction);
            Ability_Movement.Init(EGameplayTag.Ability_Movement,Ability);
            Ability_Movement_Jump.Init(EGameplayTag.Ability_Movement_Jump,Ability_Movement);
            Ability_Movement_Move.Init(EGameplayTag.Ability_Movement_Move,Ability_Movement);
            Ability_Passive.Init(EGameplayTag.Ability_Passive,Ability);
            Ability_Passive_Resurrection.Init(EGameplayTag.Ability_Passive_Resurrection,Ability_Passive);
            Ability_Test.Init(EGameplayTag.Ability_Test,Ability);
            Event.Init(EGameplayTag.Event,EmptyTag);
            Event_Camera.Init(EGameplayTag.Event_Camera,Event);
            Event_Camera_MoveToTarget.Init(EGameplayTag.Event_Camera_MoveToTarget,Event_Camera);
            Event_EquipItem.Init(EGameplayTag.Event_EquipItem,Event);
            _enumToTagMap.Add(EGameplayTag.None, EmptyTag);
            _enumToTagMap.Add(EGameplayTag.Ability, Ability);
            _enumToTagMap.Add(EGameplayTag.Ability_Active, Ability_Active);
            _enumToTagMap.Add(EGameplayTag.Ability_Active_Attack, Ability_Active_Attack);
            _enumToTagMap.Add(EGameplayTag.Ability_Active_Attack_Relay, Ability_Active_Attack_Relay);
            _enumToTagMap.Add(EGameplayTag.Ability_Active_Attack_Strong, Ability_Active_Attack_Strong);
            _enumToTagMap.Add(EGameplayTag.Ability_Active_Attack_Ultimate, Ability_Active_Attack_Ultimate);
            _enumToTagMap.Add(EGameplayTag.Ability_Active_Attack_Weak, Ability_Active_Attack_Weak);
            _enumToTagMap.Add(EGameplayTag.Ability_Active_Dash, Ability_Active_Dash);
            _enumToTagMap.Add(EGameplayTag.Ability_Active_Guard, Ability_Active_Guard);
            _enumToTagMap.Add(EGameplayTag.Ability_Active_Hurt, Ability_Active_Hurt);
            _enumToTagMap.Add(EGameplayTag.Ability_Active_PickUpItem, Ability_Active_PickUpItem);
            _enumToTagMap.Add(EGameplayTag.Ability_Debug, Ability_Debug);
            _enumToTagMap.Add(EGameplayTag.Ability_Debug_Console, Ability_Debug_Console);
            _enumToTagMap.Add(EGameplayTag.Ability_Die, Ability_Die);
            _enumToTagMap.Add(EGameplayTag.Ability_Interaction, Ability_Interaction);
            _enumToTagMap.Add(EGameplayTag.Ability_Interaction_UsePortal, Ability_Interaction_UsePortal);
            _enumToTagMap.Add(EGameplayTag.Ability_Movement, Ability_Movement);
            _enumToTagMap.Add(EGameplayTag.Ability_Movement_Jump, Ability_Movement_Jump);
            _enumToTagMap.Add(EGameplayTag.Ability_Movement_Move, Ability_Movement_Move);
            _enumToTagMap.Add(EGameplayTag.Ability_Passive, Ability_Passive);
            _enumToTagMap.Add(EGameplayTag.Ability_Passive_Resurrection, Ability_Passive_Resurrection);
            _enumToTagMap.Add(EGameplayTag.Ability_Test, Ability_Test);
            _enumToTagMap.Add(EGameplayTag.Event, Event);
            _enumToTagMap.Add(EGameplayTag.Event_Camera, Event_Camera);
            _enumToTagMap.Add(EGameplayTag.Event_Camera_MoveToTarget, Event_Camera_MoveToTarget);
            _enumToTagMap.Add(EGameplayTag.Event_EquipItem, Event_EquipItem);

        }
    }
}
public enum EGameplayTag
{
    None,
    Ability = 1,
    Ability_Active = 2,
    Ability_Active_Attack = 3,
    Ability_Active_Attack_Relay = 23,
    Ability_Active_Attack_Strong = 4,
    Ability_Active_Attack_Ultimate = 24,
    Ability_Active_Attack_Weak = 5,
    Ability_Active_Dash = 22,
    Ability_Active_Guard = 21,
    Ability_Active_Hurt = 6,
    Ability_Active_PickUpItem = 20,
    Ability_Debug = 25,
    Ability_Debug_Console = 26,
    Ability_Die = 7,
    Ability_Interaction = 19,
    Ability_Interaction_UsePortal = 28,
    Ability_Movement = 8,
    Ability_Movement_Jump = 9,
    Ability_Movement_Move = 10,
    Ability_Passive = 17,
    Ability_Passive_Resurrection = 18,
    Ability_Test = 16,
    Event = 13,
    Event_Camera = 14,
    Event_Camera_MoveToTarget = 15,
    Event_EquipItem = 27,
}

