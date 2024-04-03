/*
 * Class: AIController
 * Author: Yuchan Bae
 * Created: 2024년 3월 29일 금요일
 * Description: 적대 캐릭터의 기본 AI 컨트롤러
 */
using System;
using System.Collections;
using Character;
using Interaction;
using Inventory;
using UI;
using UnityEngine;
using Random = UnityEngine.Random;

namespace AI
{
    public class AIController : MonoBehaviour
    {
        private CharacterBase _character = null;
        public CharacterBase ControlledCharacter { get { return _character; } }

        private float _initX;
        private float _destX;
        private float _moveDirection = 0f;
        private GameObject _target;

        private GameObject target
        {
            get
            {
                if (_target != null && _target.GetComponent<CharacterBase>()?.CharacterState == ECharacterState.Die)
                {
                    _target = null;
                }
                return _target;
            }
        }
        public float SearchRange = 2f;
        private Coroutine _updateAICoroutine;
        public float TickRate = 0.1f;
        private bool _canTick = false;

        public float AttackDelay = 1f;
        public bool CanTick
        {
            get
            {
                return _canTick;
            }
            set
            {
                if (!_canTick && value == true && _character != null)
                {
                    _updateAICoroutine = StartCoroutine(CoUpdateAI());
                    _canTick = true;
                }

                if (_canTick && value == false)
                {
                    StopCoroutine(_updateAICoroutine);
                    _updateAICoroutine = null;
                    _canTick = false;
                }
            }
        }
        
        protected virtual void Awake()
        {
            _character = GetComponent<CharacterBase>();
            _initX = transform.position.x;
            
        }

        protected virtual void Start()
        {
            _target = GameObject.FindGameObjectWithTag("Player");
            CanTick = true;
            _character.CharacterState = ECharacterState.Idle;
            
            // Temp
            Transform healthBarTransform = transform.Find("HealthBar/Image_HealthBar");
            UI_EnemyHealthBar healthBar = healthBarTransform.GetComponent<UI_EnemyHealthBar>();

            _character.OnHealthChanged += (value) =>
            {
                if (healthBar != null)
                {
                    healthBar.currentHealth = value;    
                }
            };

            healthBar.currentHealth = _character.CurrentHealth;
            healthBar.maxHealth = _character.MaxHealth;
        }
        
        protected virtual void FixedUpdate()
        {
            _character.UpdateMove(_moveDirection);
        }

        protected IEnumerator CoUpdateAI()
        {
            while (true)
            {
                Debug.Log(_character.CharacterState.ToString());
                switch (_character.CharacterState)
                {
                    case ECharacterState.Idle :
                        DoIdle();
                        break;
                    case ECharacterState.Walk :
                        DoMove();
                        break;
                    case ECharacterState.Attack :
                        DoAttack();
                        break;
                    case ECharacterState.Die :
                        DoDie();
                        break;
                    default:
                        break;
                }

                if (TickRate > 0)
                {
                    yield return new WaitForSeconds(TickRate);
                }
                else
                {
                    yield return null;
                }
            }
        }
        
        #region Behavior
        protected virtual void DoIdle()
        {
            // 탐색 범위 안에 플레이어가 들어온 경우 플레이어를 향해 이동
            if (target != null && Mathf.Abs(target.transform.position.x - transform.position.x) <= SearchRange)
            {
                _destX = target.transform.position.x;
                _character.CharacterState = ECharacterState.Walk;
                return;
            }

            // 플레이어가 공격 범위 안에 있을 경우 공격 수행
            if (IsCloseToAttack())
            {
                DoAttack();
                return;
            }
            
            // 일정 확률로 정찰 수행 
            int patrolChance = 10;
            int rand = Random.Range(0, 100);
            if (rand <= patrolChance)
            {
                float randPos =_initX + Random.Range(-2f, 2f);
                if (Mathf.Abs(_destX - randPos) < 0.5)
                {
                    return;
                }

                _destX = randPos;
                _character.CharacterState = ECharacterState.Walk;
                return;
            }     
        }

        protected virtual void DoMove()
        {
            float destRange = _destX - transform.position.x;
            
            if (destRange > 0) // 타겟이 오른쪽에 있을 경우
            {
                _moveDirection = 1f;
            }
            else if(destRange < 0) // 타겟이 왼쪽에 있을 경우
            {
                _moveDirection = -1f;
            }
            
            // 이동 방향을 바라보도록 방향 조정
            if (_moveDirection * _character.ForwardDirection < 0)
            {
                _character.ForwardDirection = _moveDirection;
            }
            
            // 플레이어가 공격 범위 안에 있을 경우 공격 수행
            if (IsCloseToAttack())
            {
                DoAttack();
                return;
            }
            
            if (Mathf.Abs(_destX - transform.position.x) < 0.1)
            {
                _moveDirection = 0f;
                _character.CharacterState = ECharacterState.Idle;
            }
        }

        protected virtual void DoAttack()
        {
            FacingToTarget();
            _character.PlayAttack();
        }

        [SerializeField]
        private GameObject _goldUIPrefab = null;
        protected virtual void DoDie()
        {
            // 캐릭터 사망시 플레이어에게 골드 지급
            if (target != null)
            {
                CharacterBase targetCharacter = target.GetComponent<CharacterBase>();
                
                if (targetCharacter is IInventoryInterface inventoryInterface)
                {
                    InventoryComponent inventory = inventoryInterface.GetInventory();

                    if (_character is IEnemyInterface enemyInterface)
                    {
                        int droppedGold = enemyInterface.GetDropGold();
                        inventory.Gold += droppedGold;
                        if (_goldUIPrefab != null)
                        {
                            GameObject go = GameObject.Instantiate(_goldUIPrefab, _character.transform.position + new Vector3(0.3f,0.3f,0f), Quaternion.identity);
                            UI_FloatingText floatingText = go.GetComponentInChildren<UI_FloatingText>();
                            floatingText.SetTextAndPlay("+"+droppedGold.ToString().ToString(),"DropGoldAnim");

                        }
                    }
                }
            }

            CanTick = false;
        }
        
        #endregion

        protected bool IsCloseToAttack()
        {
            return target != null && Mathf.Abs(_target.transform.position.x - transform.position.x) <= _character.AttackRange;
        }

        protected void FacingToTarget()
        {
            if (target != null)
            {
                _character.ForwardDirection = _target.transform.position.x - transform.position.x > 0 ? 1f : -1f;
            }
        }
    }
}