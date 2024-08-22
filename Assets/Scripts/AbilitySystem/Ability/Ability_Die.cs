/*
 * Class: Ability_EnemyDie
 * Author: Yuchan Bae
 * Created: 2024년 4월 7일 일요일
 * Description: 캐릭터의 사망 이벤트를 처리하는 어빌리티
 */

using Character;
using Controller;
using Controller.AI;
using CustomEvents;
using Interaction;
using Inventory;
using QuestSystem;
using Sound;
using Stages;
using UnityEngine;
using Utils;

namespace AbilitySystem.Ability
{
    public class Ability_Die : AbilityBase
    {
        public bool DestroyOnDie = true;
        public bool ShouldShowOutline = true;
        public Color OutlineColor = Color.white;
        public float PixelOutlineWidth = 2.0f;
        
        private Coroutine _dieTask;
        private ControllerBase _controller;
        private SpriteRenderer _spriteRenderer;
        
        public override void Init(AbilitySystemComponent ownerASC, AbilitySpec spec)
        {
            base.Init(ownerASC, spec);
            _controller = OwnerCharacter.GetController<ControllerBase>();
            _spriteRenderer = OwnerCharacter.CharacterSpriteRenderer;
        }

        protected override void OnActivateAbility()
        {
            base.OnActivateAbility();
            
            if (ShouldShowOutline)
            {
                _spriteRenderer.SetOutline(1.0f,OutlineColor,PixelOutlineWidth);    
            }
            Die();
        }

        protected override void OnCanceledAbility(SceneObject instigator)
        {
            if (_dieTask != null)
            {
                StopCoroutine(_dieTask);
                _dieTask = null;
            }
        }


        protected override void UpdateAbility()
        {
            base.UpdateAbility();
            OwnerCharacter.PlayAnimation("Die");
        }

        private void Die()
        {
            if (_controller is AIController aiController)
            {
                aiController.CharacterState = ECharacterState.Die;
            }
            
            if (OwnerCharacter.CompareTag("Enemy"))
            {
                if (!OwnerCharacter.TryGetComponent(out AIController controller))
                {
                    return;
                }
                
                // 캐릭터 사망시 플레이어에게 골드 지급
                if (controller.FollowTarget != null)
                {
                    CharacterBase targetCharacter = controller.FollowTarget.GetComponent<CharacterBase>();
                    PlayerController pc = targetCharacter.GetController<PlayerController>();
                    
                    if (targetCharacter is IInventoryInterface inventoryInterface)
                    {
                        InventoryComponent inventory = inventoryInterface.GetInventory();

                        if (OwnerCharacter is IEnemyInterface enemyInterface)
                        {
                            int droppedGold = enemyInterface.GetDropGold();
                            inventory.Gold += droppedGold;
                            pc.ShowDropGoldAnimation(droppedGold);
                        }
                    }
                }
                
                // 퀘스트 업데이트
                {
                    QuestNotify notify = new QuestNotify
                    {
                        ConditionType = EQuestConditionType.DefeatEnemy, 
                        TargetId = OwnerCharacter.CharacterId
                    };
                    Managers.QuestManager.NotifyQuestEvent(notify);
                }

                StageBase parentStage = OwnerCharacter.GetFirstParentComponent<StageBase>();
                if (parentStage != null)
                {
                    QuestNotify notify = new QuestNotify
                    {
                        ConditionType = EQuestConditionType.Elimination, 
                        TargetId = parentStage.StageId
                    }; 
                    Managers.QuestManager.NotifyQuestEvent(notify);
                }
            }

            if (DestroyOnDie)
            {
                _dieTask = this.WaitSeconds(3f, (() =>
                {
                    Destroy(OwnerCharacter.gameObject);
                    EndAbility();
                }));
            }
        }
    }
}