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
using Item;
using QuestSystem;
using Sound;
using Stages;
using System.Collections.Generic;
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
                this.WaitSeconds(OwnerCharacter.GetAnimationLength("Die")/1.2f, (() =>
                {
                    DropGold();
                    DropItem();
                }));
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

        private void DropGold()
        {
            if (!OwnerCharacter.TryGetComponent(out AIController controller))
            {
                return;
            }
            if (controller.FollowTarget != null)
            {
                CharacterBase targetCharacter = controller.FollowTarget.GetComponent<CharacterBase>();
                PlayerController pc = targetCharacter.GetController<PlayerController>();
                 
                // 캐릭터 사망시 플레이어에게 골드 지급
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
        }

        private void DropItem()
        {
            //아이템 드랍
            var characterData = Managers.DataManager.GetCharacterData(OwnerCharacter.CharacterId);
            if (characterData != null)
            {
                List<ItemDrop> droppedItems = new List<ItemDrop>();
                foreach (int tableId in characterData.DropTableIDs)
                {
                    var tableData = Managers.DataManager.GetItemDropTable(tableId);
                    if (tableData != null)
                    {
                        droppedItems.AddRange(tableData.GetDroppedItems());
                    }
                }

                if (droppedItems.Count > 0)
                {
                    int total = droppedItems.Count;
                    float spacing = 0.3f;
                    float startX = OwnerCharacter.transform.position.x - (total - 1) / 2f * spacing;

                    StageBase stage = Managers.Gameplay.GetCurrentStage();
                    LayerMask groundLayer = GameplayLibrary.GroundLayer;
                    float checkRadius = 0.15f; // 충돌 체크를 위한 반지름

                    for (int i = 0; i < total; i++)
                    {
                        int itemId = droppedItems[i].ItemId;
                        int amount = droppedItems[i].DropAmount;

                        // 각 오브젝트의 위치 계산
                        float spawnX = startX + i * spacing;
                        var ownerPosition = OwnerCharacter.transform.position;
                        Vector3 spawnPosition = new Vector3(spawnX, ownerPosition.y + 0.2f, ownerPosition.z);

                        // 충돌 감지 (Ground 레이어와의 충돌 체크)
                        if (Physics2D.OverlapCircle(spawnPosition, checkRadius, groundLayer))
                        {
                            spawnPosition = ownerPosition;
                        }

                        // 오브젝트 생성
                        var spawned = GameplayLibrary.SpawnItem(stage, itemId, spawnPosition, amount);
                        if (spawned != null)
                        {
                            spawned.ItemRigidbody.AddForce(new Vector2(0, 1.0f), ForceMode2D.Impulse);
                        }
                    }
                }
            }
        }
    }
}