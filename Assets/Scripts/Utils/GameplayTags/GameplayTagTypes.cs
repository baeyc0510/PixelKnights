/*
 * Class: GameplayTagTypes
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: (Write DESCRIPTION)
 */

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utils.GameplayTags
{
    [System.Serializable]
    public class GameplayTagContainer
    {
        [SerializeField]
        private List<EGameplayTag> gameplayTags = new List<EGameplayTag>();

        
        private HashSet<EGameplayTag> _tags = new HashSet<EGameplayTag>();
        private HashSet<EGameplayTag> _familyTags = new HashSet<EGameplayTag>();
        
        public HashSet<EGameplayTag> Tags
        {
            get
            {
                EnsureInit();
                return _tags;
            }
        }
        public HashSet<EGameplayTag> FamilyTags
        {
            get
            {
                EnsureInit();
                return _familyTags;
            }
        }

        private bool _initialized = false;
        public void Init()
        {
            foreach (EGameplayTag gameplayTag in gameplayTags)
            {
                AddTag(gameplayTag);
            }

            _initialized = true;
        }

        private void EnsureInit()
        {
            if (!_initialized)
            {
                Init();
            }
        }
        public void AddTag(EGameplayTag gameplayTag)
        {
            _tags.Add(gameplayTag);
            
            GameplayTag tagToAdd = GameplayTags.FromEnum(gameplayTag);
            
            List<EGameplayTag> familyTags = new List<EGameplayTag>();
            tagToAdd.GetFamily(familyTags);
            
            _familyTags.UnionWith(familyTags);
        }
        
        public bool ContainsExact(EGameplayTag gameplayTag)
        {
            EnsureInit();
            return _tags.Contains(gameplayTag);
        }

        public bool ContainsAny(EGameplayTag gameplayTag)
        {
            EnsureInit();
            return _familyTags.Contains(gameplayTag);
        }

        public bool MatachesAnyExact(GameplayTagContainer otherContainer)
        {
            EnsureInit();
            return _tags.Overlaps(otherContainer.Tags);
        }

        public bool MatchesAny(GameplayTagContainer otherContainer)
        {
            EnsureInit();
            return _familyTags.Overlaps(otherContainer.Tags);
        }
    }
}