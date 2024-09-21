/*
 * Class: NPC_Master
 * Author: Yuchan Bae
 * Created: 2024년 8월 18일 일요일
 * Description: (Write DESCRIPTION)
 */

using AbilitySystem;
using Character.Player;
using GameplayTagSystem;
using GameplayTagSystem.Event;
using QuestSystem;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Character.NPC
{
    public class NPC_Master : NPCBase
    {
        private List<UnregisterEventHandle> _handles = new List<UnregisterEventHandle>();
        public override void OnCompleteQuest(int questId)
        {
            base.OnCompleteQuest(questId);
            
            CurrentChatId = -1;
        }

        protected override void Start()
        {
            base.Start();

            WaitPlayerAbility(GameplayTags.Ability_Active_Attack_Weak);
            WaitPlayerAbility(GameplayTags.Ability_Active_Attack_Strong);
            WaitPlayerAbility(GameplayTags.Ability_Active_Attack_Relay);
            WaitPlayerAbility(GameplayTags.Ability_Active_Dash);
            WaitPlayerAbility(GameplayTags.Ability_Active_Guard);
        }

        private void WaitPlayerAbility(GameplayTag abilityTag)
        {
            PlayerBase player = Managers.Gameplay.GetPlayer();
            if (player != null)
            {
                AbilitySystemComponent _asc = player.GetAbilitySystemComponent();



                UnregisterEventHandle handle = _asc.WaitAbilityEvent(EAbilityEventType.OnActivate, abilityTag,
                    (() => NotifyUseAbilityEvent(abilityTag)));
                
                _handles.Add(handle);
            }
        }

        private void NotifyUseAbilityEvent(GameplayTag abilityTag)
        {
            Managers.QuestManager.NotifyQuestEvent(new QuestNotify(EQuestConditionType.UseAbility,-1,abilityTag));
        }
        
        protected override void OnDestroy()
        {
            base.OnDestroy();
            foreach (var handle in _handles)
            {
                handle.Invoke();
            }
        }

        public override void EndDialogue(int dialogueId, int choiceId, bool hasNextDialogue)
        {
            base.EndDialogue(dialogueId, choiceId, hasNextDialogue);
        }
    }
}