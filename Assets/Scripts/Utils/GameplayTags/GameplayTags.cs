
namespace Utils.GameplayTags
{
    using System.Collections.Generic;
    public class GameplayTags
    {
        private Dictionary<EGameplayTag, GameplayTag> _enumToTagMap = new Dictionary<EGameplayTag, GameplayTag>();
        
        private static GameplayTags _instance;

        public static GameplayTags Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new GameplayTags();
                    _instance.Init();
                }

                return _instance;
            }
        }
    
        public static GameplayTag FromEnum(EGameplayTag enumValue)
        {
            return Instance._enumToTagMap[enumValue];
        }
        private GameplayTag _EmptyTag = new GameplayTag();
        public GameplayTag EmptyTag => Instance._EmptyTag;

        private GameplayTag _Ability = new GameplayTag();
        public GameplayTag Ability => Instance._Ability;

        private GameplayTag _Ability_Active = new GameplayTag();
        public GameplayTag Ability_Active => Instance._Ability_Active;

        private GameplayTag _Ability_Active_Attack = new GameplayTag();
        public GameplayTag Ability_Active_Attack => Instance._Ability_Active_Attack;

        private GameplayTag _Ability_Active_Attack_Relay = new GameplayTag();
        public GameplayTag Ability_Active_Attack_Relay => Instance._Ability_Active_Attack_Relay;

        private GameplayTag _Ability_Active_Attack_Strong = new GameplayTag();
        public GameplayTag Ability_Active_Attack_Strong => Instance._Ability_Active_Attack_Strong;

        private GameplayTag _Ability_Active_Attack_Ultimate = new GameplayTag();
        public GameplayTag Ability_Active_Attack_Ultimate => Instance._Ability_Active_Attack_Ultimate;

        private GameplayTag _Ability_Active_Attack_Weak = new GameplayTag();
        public GameplayTag Ability_Active_Attack_Weak => Instance._Ability_Active_Attack_Weak;

        private GameplayTag _Ability_Active_Dash = new GameplayTag();
        public GameplayTag Ability_Active_Dash => Instance._Ability_Active_Dash;

        private GameplayTag _Ability_Active_Guard = new GameplayTag();
        public GameplayTag Ability_Active_Guard => Instance._Ability_Active_Guard;

        private GameplayTag _Ability_Active_Hurt = new GameplayTag();
        public GameplayTag Ability_Active_Hurt => Instance._Ability_Active_Hurt;

        private GameplayTag _Ability_Active_PickUpItem = new GameplayTag();
        public GameplayTag Ability_Active_PickUpItem => Instance._Ability_Active_PickUpItem;

        private GameplayTag _Ability_Debuff = new GameplayTag();
        public GameplayTag Ability_Debuff => Instance._Ability_Debuff;

        private GameplayTag _Ability_Debuff_Stun = new GameplayTag();
        public GameplayTag Ability_Debuff_Stun => Instance._Ability_Debuff_Stun;

        private GameplayTag _Ability_Debug = new GameplayTag();
        public GameplayTag Ability_Debug => Instance._Ability_Debug;

        private GameplayTag _Ability_Debug_Console = new GameplayTag();
        public GameplayTag Ability_Debug_Console => Instance._Ability_Debug_Console;

        private GameplayTag _Ability_Die = new GameplayTag();
        public GameplayTag Ability_Die => Instance._Ability_Die;

        private GameplayTag _Ability_Interaction = new GameplayTag();
        public GameplayTag Ability_Interaction => Instance._Ability_Interaction;

        private GameplayTag _Ability_Interaction_UsePortal = new GameplayTag();
        public GameplayTag Ability_Interaction_UsePortal => Instance._Ability_Interaction_UsePortal;

        private GameplayTag _Ability_Movement = new GameplayTag();
        public GameplayTag Ability_Movement => Instance._Ability_Movement;

        private GameplayTag _Ability_Movement_Jump = new GameplayTag();
        public GameplayTag Ability_Movement_Jump => Instance._Ability_Movement_Jump;

        private GameplayTag _Ability_Movement_Move = new GameplayTag();
        public GameplayTag Ability_Movement_Move => Instance._Ability_Movement_Move;

        private GameplayTag _Ability_Passive = new GameplayTag();
        public GameplayTag Ability_Passive => Instance._Ability_Passive;

        private GameplayTag _Ability_Passive_Resurrection = new GameplayTag();
        public GameplayTag Ability_Passive_Resurrection => Instance._Ability_Passive_Resurrection;

        private GameplayTag _Ability_Test = new GameplayTag();
        public GameplayTag Ability_Test => Instance._Ability_Test;

        private GameplayTag _Event = new GameplayTag();
        public GameplayTag Event => Instance._Event;

        private GameplayTag _Event_Camera = new GameplayTag();
        public GameplayTag Event_Camera => Instance._Event_Camera;

        private GameplayTag _Event_Camera_MoveToTarget = new GameplayTag();
        public GameplayTag Event_Camera_MoveToTarget => Instance._Event_Camera_MoveToTarget;

        private GameplayTag _Event_EquipItem = new GameplayTag();
        public GameplayTag Event_EquipItem => Instance._Event_EquipItem;

        private GameplayTag _Status = new GameplayTag();
        public GameplayTag Status => Instance._Status;

        private GameplayTag _Status_Debuff = new GameplayTag();
        public GameplayTag Status_Debuff => Instance._Status_Debuff;

        private GameplayTag _Status_Debuff_Stun = new GameplayTag();
        public GameplayTag Status_Debuff_Stun => Instance._Status_Debuff_Stun;


        public void Init()
        {
            _enumToTagMap.Add(EGameplayTag.None, EmptyTag);
            _enumToTagMap.Add(EGameplayTag.Ability,Ability);
            _enumToTagMap.Add(EGameplayTag.Ability_Active,Ability_Active);
            _enumToTagMap.Add(EGameplayTag.Ability_Active_Attack,Ability_Active_Attack);
            _enumToTagMap.Add(EGameplayTag.Ability_Active_Attack_Relay,Ability_Active_Attack_Relay);
            _enumToTagMap.Add(EGameplayTag.Ability_Active_Attack_Strong,Ability_Active_Attack_Strong);
            _enumToTagMap.Add(EGameplayTag.Ability_Active_Attack_Ultimate,Ability_Active_Attack_Ultimate);
            _enumToTagMap.Add(EGameplayTag.Ability_Active_Attack_Weak,Ability_Active_Attack_Weak);
            _enumToTagMap.Add(EGameplayTag.Ability_Active_Dash,Ability_Active_Dash);
            _enumToTagMap.Add(EGameplayTag.Ability_Active_Guard,Ability_Active_Guard);
            _enumToTagMap.Add(EGameplayTag.Ability_Active_Hurt,Ability_Active_Hurt);
            _enumToTagMap.Add(EGameplayTag.Ability_Active_PickUpItem,Ability_Active_PickUpItem);
            _enumToTagMap.Add(EGameplayTag.Ability_Debuff,Ability_Debuff);
            _enumToTagMap.Add(EGameplayTag.Ability_Debuff_Stun,Ability_Debuff_Stun);
            _enumToTagMap.Add(EGameplayTag.Ability_Debug,Ability_Debug);
            _enumToTagMap.Add(EGameplayTag.Ability_Debug_Console,Ability_Debug_Console);
            _enumToTagMap.Add(EGameplayTag.Ability_Die,Ability_Die);
            _enumToTagMap.Add(EGameplayTag.Ability_Interaction,Ability_Interaction);
            _enumToTagMap.Add(EGameplayTag.Ability_Interaction_UsePortal,Ability_Interaction_UsePortal);
            _enumToTagMap.Add(EGameplayTag.Ability_Movement,Ability_Movement);
            _enumToTagMap.Add(EGameplayTag.Ability_Movement_Jump,Ability_Movement_Jump);
            _enumToTagMap.Add(EGameplayTag.Ability_Movement_Move,Ability_Movement_Move);
            _enumToTagMap.Add(EGameplayTag.Ability_Passive,Ability_Passive);
            _enumToTagMap.Add(EGameplayTag.Ability_Passive_Resurrection,Ability_Passive_Resurrection);
            _enumToTagMap.Add(EGameplayTag.Ability_Test,Ability_Test);
            _enumToTagMap.Add(EGameplayTag.Event,Event);
            _enumToTagMap.Add(EGameplayTag.Event_Camera,Event_Camera);
            _enumToTagMap.Add(EGameplayTag.Event_Camera_MoveToTarget,Event_Camera_MoveToTarget);
            _enumToTagMap.Add(EGameplayTag.Event_EquipItem,Event_EquipItem);
            _enumToTagMap.Add(EGameplayTag.Status,Status);
            _enumToTagMap.Add(EGameplayTag.Status_Debuff,Status_Debuff);
            _enumToTagMap.Add(EGameplayTag.Status_Debuff_Stun,Status_Debuff_Stun);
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
            Ability_Debuff.Init(EGameplayTag.Ability_Debuff,Ability);
            Ability_Debuff_Stun.Init(EGameplayTag.Ability_Debuff_Stun,Ability_Debuff);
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
            Status.Init(EGameplayTag.Status,EmptyTag);
            Status_Debuff.Init(EGameplayTag.Status_Debuff,Status);
            Status_Debuff_Stun.Init(EGameplayTag.Status_Debuff_Stun,Status_Debuff);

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
    Ability_Debuff = 32,
    Ability_Debuff_Stun = 33,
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
    Status = 29,
    Status_Debuff = 30,
    Status_Debuff_Stun = 31,
}

