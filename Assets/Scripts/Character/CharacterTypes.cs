using AbilitySystem;
using AbilitySystem.Effect;
using Character.NPC;
using System.Collections.Generic;
using UnityEngine;

namespace Character
{
    // FSM 패턴에 사용되는 캐릭터 State
    public enum ECharacterState
    {
        None,
        Idle,
        Walk,
        Jump,
        Attack,
        Hurt,
        Die,
        Sleep,
        Intro
    }

    public enum ECharacterType
    {
        Player = 0,
        Enemy = 10,
        NPC = 20,
    }
    
    [System.Serializable]
    public class CharacterData
    {
        [SerializeField] private ECharacterType _characterType; 
        [SerializeField] private int _characterID; // 캐릭터 고유 ID
        [SerializeField] private string _characterName; // 캐릭터 이름
        [SerializeField] private Sprite _profileImage; // 캐릭터 프로필 이미지
        [SerializeField] private EffectData _defaultAttributes = new EffectData(); // 기본 스탯
        [SerializeField] private AbilitySet _defaultAbilities = new AbilitySet();
        [SerializeField] private int _enemyDropGold;
        [SerializeField] private List<int> _dropTableIDs = new List<int>();
        [SerializeField] private List<NPCQuest> _npcQuests = new List<NPCQuest>();
        [SerializeField] private List<NPCChat> _npcChats = new List<NPCChat>();
        
        public ECharacterType CharacterType => _characterType;
        public int CharacterID => _characterID;
        public string CharacterName => _characterName;
        public Sprite ProfileImage => _profileImage;
        public EffectData DefaultAttributes => _defaultAttributes;
        public AbilitySet DefaultAbilities => _defaultAbilities;
        public int EnemyDropGold => _enemyDropGold;
        public List<int> DropTableIDs => _dropTableIDs;
        public List<NPCQuest> NpcQuests => _npcQuests;
        public List<NPCChat> NpcChats => _npcChats;
    }
}