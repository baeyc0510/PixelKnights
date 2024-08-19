/*
 * Class: NPC_Master
 * Author: Yuchan Bae
 * Created: 2024년 8월 18일 일요일
 * Description: (Write DESCRIPTION)
 */

using AbilitySystem;
using Character.Player;
using QuestSystem;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Character.NPC
{
    public class NPC_Master : NPCBase
    {
        private List<Action> _handles = new List<Action>();
        public override void CompleteQuest(int sourceId, int questId)
        {
            base.CompleteQuest(sourceId, questId);
            
            if (sourceId == CharacterId)
            {
                CurrentChatId = -1;
            }
        }

        protected override void Start()
        {
            base.Start();

            WaitPlayerAbility(EGameplayTag.Ability_Active_Attack_Weak);
            WaitPlayerAbility(EGameplayTag.Ability_Active_Attack_Strong);
            WaitPlayerAbility(EGameplayTag.Ability_Active_Attack_Relay);
            WaitPlayerAbility(EGameplayTag.Ability_Active_Dash);
            WaitPlayerAbility(EGameplayTag.Ability_Active_Guard);
        }

        private void WaitPlayerAbility(EGameplayTag abilityTag)
        {
            PlayerBase player = Managers.Gameplay.GetPlayer();
            if (player != null)
            {
                AbilitySystemComponent _asc = player.GetAbilitySystemComponent();

                Action handle = _asc.WaitOnActivateAbility(abilityTag, (() =>
                {
                    Managers.QuestManager.NotifyQuestEvent(new QuestNotify(EQuestConditionType.UseAbility,-1,abilityTag));
                }));
                
                _handles.Add(handle);
            }
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            foreach (var handle in _handles)
            {
                handle?.Invoke();
            }
        }
    }
}