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
using UnityEngine;
using Utils;

namespace AbilitySystem.Ability
{
    public class Ability_Die : AbilityBase
    {
        public bool ShouldShowOutline = true;
        public Color OutlineColor = Color.white;
        public float OutlineWidth = 0.1f;
        [field:SerializeField] public AudioClip PlayClip { get; set; }
        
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
            Managers.SoundManager.PlaySound(PlayClip, ESoundType.SFX, PlayClip.name, false);
            if (ShouldShowOutline)
            {
                _spriteRenderer.SetOutline(1.0f,OutlineColor,OutlineWidth);    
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

            OwnerASC.NotifyEvent(EEventNames.Die);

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
                if (controller.Target != null)
                {
                    CharacterBase targetCharacter = controller.Target.GetComponent<CharacterBase>();
                
                    if (targetCharacter is IInventoryInterface inventoryInterface)
                    {
                        InventoryComponent inventory = inventoryInterface.GetInventory();

                        if (OwnerCharacter is IEnemyInterface enemyInterface)
                        {
                            int droppedGold = enemyInterface.GetDropGold();
                            inventory.Gold += droppedGold;
                        }
                    }
                }
            }

            _dieTask = this.WaitSeconds(3f, (() =>
            {
                Destroy(OwnerCharacter.gameObject);
                EndAbility();
            }));
        }
    }
}