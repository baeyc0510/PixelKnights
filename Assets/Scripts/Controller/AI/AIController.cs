/*
 * Class: AIController
 * Author: Yuchan Bae
 * Created: 2024년 3월 29일 금요일
 * Description: 적대 캐릭터의 기본 AI 컨트롤러
 */

using System.Collections;
using AbilitySystem;
using Character;
using Interaction;
using Inventory;
using UI;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Controller.AI
{
    public class AIController : ControllerBase
    {
        private CharacterBase _character = null;
        public CharacterBase ControlledCharacter { get { return _character; } }

        private float _initX;
        public float DestX;
        public float MoveDirection = 0f;
        private GameObject _target;

        public GameObject Target
        {
            get
            {
                if (_target != null && _target.GetComponent<CharacterBase>()?.IsDead == true)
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
        
        // State
        private ECharacterState _characterState = ECharacterState.None;
        public virtual ECharacterState CharacterState
        {
            get
            {
                return _characterState;
            }
            set
            {
                if (_characterState != value && _characterState != ECharacterState.Die)
                {
                    _characterState = value;
                }
            }
        }
        
        protected AbilitySystemComponent CharacterASC;
        
        public GameObject GoldUIPrefab = null;
        
        protected override void Awake()
        {
            base.Awake();
            _character = GetComponent<CharacterBase>();
            _initX = transform.position.x;
            
        }

        protected override void Start()
        {
            base.Start();
            _target = GameObject.FindGameObjectWithTag("Player");
            CanTick = true;
            CharacterState = ECharacterState.Idle;
            
            CharacterASC = _character.GetAbilitySystemComponent();
            
            // Temp
            Transform healthBarTransform = transform.Find("HealthBar/Image_HealthBar");
            UI_EnemyHealthBar healthBar = healthBarTransform.GetComponent<UI_EnemyHealthBar>();

            _character.GetAttributeSet().GetAttribute(EAttributeDef.Health).OnAttributeValueChanged += (oldValue, currentValue) =>
            {
                if (healthBar != null)
                {
                    healthBar.CurrentValue = currentValue;    
                }
            };
            _character.GetAttributeSet().GetAttribute(EAttributeDef.MaxHealth).OnAttributeValueChanged += (oldValue, currentValue) =>
            {
                if (healthBar != null)
                {
                    healthBar.MaxValue = currentValue;
                }
            };
            
            healthBar.CurrentValue = _character.CurrentHealth;
            healthBar.MaxValue = _character.MaxHealth;
            
        }

        protected IEnumerator CoUpdateAI()
        {
            while (true)
            {
                switch (CharacterState)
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
        protected Coroutine CachedWaitCoroutine = null;
        // waitTime만큼 기다린 후 CharacterState를 returnState로 변경
        public Coroutine WaitAndReturnToState(float waitTime, ECharacterState returnState , bool stopPreviousCoroutine = true)
        {
            if (stopPreviousCoroutine && CachedWaitCoroutine != null)
            {
                StopCoroutine(CachedWaitCoroutine);
            }

            if (returnState == ECharacterState.None)
            {
                returnState = ECharacterState.Idle;
            }

            CachedWaitCoroutine = StartCoroutine(CoWaitAndReturnToState(waitTime, returnState));
            return CachedWaitCoroutine;
        }
        
        IEnumerator CoWaitAndReturnToState(float waitTime, ECharacterState returnState)
        {
            // 지정된 시간만큼 대기
            yield return new WaitForSeconds(waitTime);

            // 대기 시간 후 상태 변경
            CharacterState = returnState;
        }
        
        #region Behavior
        protected virtual void DoIdle()
        {
            if (!CharacterASC.HasTag(EGameplayTag.Ability_Die) && _character.IsGrounded)
            {
                _character.PlayAnimation("Idle");
            }
            
            // 플레이어가 공격 범위 안에 있을 경우 공격 수행
            if (IsCloseToAttack())
            {
                CharacterState = ECharacterState.Attack;
                return;
            }
            
            // 탐색 범위 안에 플레이어가 들어온 경우 플레이어를 향해 이동
            if (Target != null && Mathf.Abs(Target.transform.position.x - transform.position.x) <= SearchRange)
            {
                DestX = Target.transform.position.x;
                CharacterState = ECharacterState.Walk;
                return;
            }
            
            // 일정 확률로 정찰 수행 
            int patrolChance = 5;
            int rand = Random.Range(0, 100);
            if (rand <= patrolChance)
            {
                float randPos =_initX + Random.Range(-2f, 2f);
                if (Mathf.Abs(DestX - randPos) < 0.5)
                {
                    return;
                }

                DestX = randPos;
                CharacterState = ECharacterState.Walk;
                return;
            }
        }

        protected virtual void DoMove()
        {
            if (CharacterASC.HasTag(EGameplayTag.Ability_Movement))
            {
                return;
            }
            CharacterASC.ActivateAbilityByTag(EGameplayTag.Ability_Movement_Move);
        }

        protected virtual void DoAttack()
        {
            if (CharacterASC.HasTag(EGameplayTag.Ability_Active_Attack))
            {
                return;
            }
            
            CharacterASC.ActivateAbilityByTag(EGameplayTag.Ability_Active_Attack);
        }
        
        protected virtual void DoDie()
        {
            CharacterASC.ActivateAbilityByTag(EGameplayTag.Ability_Die);
            CanTick = false;
        }
        
        #endregion
        
        public bool IsCloseToAttack()
        {
            return Target != null && Mathf.Abs(Target.transform.position.x - transform.position.x) <= _character.AttackRange;
        }

        public void FacingToTarget()
        {
            if (Target != null)
            {
                _character.ForwardDirection = Target.transform.position.x - transform.position.x > 0 ? 1f : -1f;
            }
        }

        public void ShowDropGoldAnimation()
        {
            if (GoldUIPrefab != null)
            {
                if (_character is IEnemyInterface enemyInterface)
                {
                    int droppedGold = enemyInterface.GetDropGold();
                    GameObject go = GameObject.Instantiate(GoldUIPrefab, _character.transform.position + new Vector3(0.3f,0.3f,0f), Quaternion.identity);
                    UI_FloatingText floatingText = go.GetComponentInChildren<UI_FloatingText>();
                    floatingText.SetTextAndPlay("+"+droppedGold.ToString().ToString(),"DropGoldAnim");
                }
            }
        }
    }
}