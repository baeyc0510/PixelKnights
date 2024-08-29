/*
 * Class: GameplayTagTypes
 * Author: Yuchan Bae
 * Created: 2024년 8월 25일 일요일
 * Description: (Write DESCRIPTION)
 */

using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameplayTagSystem
{
    [System.Serializable]
    public struct GameplayTag
    {
        [SerializeField] private string _literalTag;
        public string LiteralTag => _literalTag;

        public GameplayTag(string literalTag)
        {
            _literalTag = literalTag;
        }

        public bool MatchesTag(GameplayTag tagToCheck)
        {
            return GameplayTagManager.MatchesTag(this, tagToCheck);
        }

        public bool MatchesTagExact(GameplayTag tagToCheck)
        {
            return LiteralTag == tagToCheck.LiteralTag;
        }

        public bool IsValid()
        {
            return !string.IsNullOrEmpty(_literalTag);
        }
        
        public override string ToString()
        {
            return LiteralTag;
        }
        
        public override int GetHashCode()
        {
            return LiteralTag != null ? LiteralTag.GetHashCode() : 0;
        }

        public override bool Equals(object obj)
        {
            if (obj is GameplayTag)
            {
                return LiteralTag == ((GameplayTag)obj).LiteralTag;
            }
            return false;
        }
        
        public static bool operator ==(GameplayTag left, GameplayTag right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(GameplayTag left, GameplayTag right)
        {
            return !(left == right);
        }
    }

    public class GameplayTagFigure
    {
        public GameplayTag Tag { get; private set; }
        public HashSet<GameplayTag> Group { get; private set; }
        public HashSet<GameplayTag> Childs { get; private set; }
        public GameplayTagFigure(GameplayTag gameplayTag)
        {
            Tag = gameplayTag;
            Group = GameplayTagManager.GetParentTags(Tag);
            Group.Add(Tag);
            Childs = new HashSet<GameplayTag>();
        }
    }

    [System.Serializable]
    public class GameplayTagContainer
    {
        [SerializeField] private List<GameplayTag> _serializedTags = new List<GameplayTag>();
        private HashSet<GameplayTag> _tags;
        public HashSet<GameplayTag> Tags
        {
            get
            {
                if (_tags == null)
                {
                    _tags = new HashSet<GameplayTag>(_serializedTags);
                }
                return _tags;
            }
        }
        private HashSet<GameplayTag> _groupTags;
        public HashSet<GameplayTag> GroupTags
        {
            get
            {
                if (_groupTags == null)
                {
                    _groupTags = new HashSet<GameplayTag>();
                    foreach (var tag in Tags)
                    {
                        _groupTags.UnionWith(GameplayTagManager.GetGroup(tag));
                    }
                }
                return _groupTags;
            }
        }

        public GameplayTagContainer()
        {
        }

        public GameplayTagContainer(GameplayTag gameplayTag)
        {
            AddTag(gameplayTag);
        }

        /// <summary>
        /// 컨테이너에 태그 추가
        /// </summary>
        public void AddTag(GameplayTag gameplayTag)
        {
            if (HasTagExact(gameplayTag))
            {
                return;
            }
            
            Tags.Add(gameplayTag);
            GroupTags.UnionWith(GameplayTagManager.GetGroup(gameplayTag));
        }

        /// <summary>
        /// 이 컨테이너의 태그목록 중 어느 하나라도 다른 컨테이너의 부모 태그를 포함한 그룹에 속하는지 확인
        /// </summary>
        public bool OverlapsAny(GameplayTagContainer otherContainer)
        {
            if (otherContainer == null)
            {
                return false;
            }
            return otherContainer.GroupTags.Overlaps(Tags);
        }

        /// <summary>
        /// 이 컨테이너의 태그 목록 중 어느 하나라도 다른 컨테이너의 태그 목록에 존재하는지 확인
        /// </summary>
        public bool OverlapsAnyExact(GameplayTagContainer otherContainer)
        {
            if (otherContainer == null)
            {
                return false;
            }
            return otherContainer.Tags.Overlaps(Tags);
        }

        /// <summary>
        /// 컨테이너의 태그 목록 (부모를 포함한) 중 대상이 존재하는지 확인
        /// </summary>
        public bool HasTag(GameplayTag gameplayTag)
        {
            return GroupTags.Contains(gameplayTag);
        }

        /// <summary>
        /// 컨테이너의 태그 목록 중 일치하는 대상이 존재하는지 확인
        /// </summary>
        public bool HasTagExact(GameplayTag gameplayTag)
        {
            return Tags.Contains(gameplayTag);
        }
    }
    
    
    public class GameplayTagStack
    {
        private readonly Dictionary<GameplayTag, int> _tagStacks = new Dictionary<GameplayTag, int>();
        private readonly HashSet<GameplayTag> _ownTags = new HashSet<GameplayTag>();
        
        public void AddTag(GameplayTag gameplayTag)
        {
            IncreaseTagStack(gameplayTag);
        }

        public void RemoveTag(GameplayTag gameplayTag)
        {
            DecreaseTagStack(gameplayTag);
            foreach (var tag in GameplayTagManager.GetFigure(gameplayTag).Childs)
            {
                DecreaseTagStack(tag);
            }
        }

        public bool HasTag(GameplayTag gameplayTag)
        {
            if (_tagStacks.ContainsKey(gameplayTag))
            {
                return true;
            }
            
            var figure = GameplayTagManager.GetFigure(gameplayTag);
            return _ownTags.Overlaps(figure.Childs);
        }

        public bool OverlapsAny(GameplayTagContainer gameplayTags)
        {
            if (gameplayTags == null)
            {
                return false;
            }
            return gameplayTags.GroupTags.Overlaps(_ownTags);
        }
        
        private void IncreaseTagStack(GameplayTag gameplayTag)
        {
            if (_tagStacks.ContainsKey(gameplayTag))
            {
                _tagStacks[gameplayTag]++;
            }
            else
            {
                _tagStacks.Add(gameplayTag,1);
                _ownTags.Add(gameplayTag);
            }
        }
        
        private void DecreaseTagStack(GameplayTag gameplayTag)
        {
            if (_tagStacks.ContainsKey(gameplayTag))
            {
                _tagStacks[gameplayTag]--;
                if (_tagStacks[gameplayTag] <= 0)
                {
                    _tagStacks.Remove(gameplayTag);
                    _ownTags.Remove(gameplayTag);
                }
            }
        }
    }
}