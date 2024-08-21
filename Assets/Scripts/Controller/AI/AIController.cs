/*
 * Class: AIController
 * Author: Yuchan Bae
 * Created: 2024년 3월 29일 금요일
 * Description: 적대 캐릭터의 기본 AI 컨트롤러
 */

using System.Collections;
using AbilitySystem;
using Character;
using Character.Enemy;
using Interaction;
using System;
using UI;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Controller.AI
{
    public class AIController : ControllerBase
    {
        public float TickRate = 0.1f;
        public float SearchRange = 2f;
        public float MaxMoveRange = 2.0f;
        public float MinAttackRange = 1.0f;
        public float AttackDelay = 1f;
        public GameObject GoldUIPrefab;
        
        public EnemyBase ControlledCharacter => _character;
        public float DestX { get; set;}
        public float MoveDirection { get; set; }

        protected UI_EnemyHealthBar healthBar;
        protected Transform healthBarCanvas;
        private bool isFollowingTarget = false;
        
        public GameObject FollowTarget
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
                    if (_updateAICoroutine != null)
                    {
                        StopCoroutine(_updateAICoroutine);
                        _updateAICoroutine = null;    
                    }
                    _canTick = false;
                }
            }
        }
        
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
        
        private EnemyBase _character;
        private float _initX;
        private GameObject _target;
        private Coroutine _updateAICoroutine;
        private bool _canTick;
        private bool _controllerInitialized = false;
        
        // State
        private ECharacterState _characterState = ECharacterState.None;

        protected virtual void Init()
        {
            if (_controllerInitialized)
            {
                return;
            }
            
            _target = GameObject.FindGameObjectWithTag("Player");
            CanTick = true;
            CharacterState = ECharacterState.Idle;
            
            CharacterASC = _character.GetAbilitySystemComponent();
            CharacterASC.GetAttributeSet().GetAttribute(EAttributeDef.Health).OnAttributeValueChanged +=
                (value, currentValue) =>
                {
                    if (currentValue < 0.000001f) CharacterState = ECharacterState.Die;
                };

            // Temp
            healthBarCanvas = ControlledCharacter.transform.Find("HealthBar");
            
            healthBar = healthBarCanvas?.GetComponentInChildren<UI_EnemyHealthBar>(true);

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

            if (healthBar != null)
            {
                healthBar.CurrentValue = _character.CurrentHealth;
                healthBar.MaxValue = _character.MaxHealth;    
            }
        }
        
        protected virtual IEnumerator CoUpdateAI()
        {
            while (true)
            {
                if (FollowTarget != null && isFollowingTarget)
                {
                    DestX = FollowTarget.transform.position.x;
                    
                    // MaxMoveRange를 넘어 이동한 경우 initX로 복귀
                    if (Mathf.Abs(ControlledCharacter.transform.position.x - _initX) > MaxMoveRange && Mathf.Abs(FollowTarget.transform.position.x - ControlledCharacter.transform.position.x) > SearchRange)
                    {
                        isFollowingTarget = false;
                        DestX = _initX;
                        CharacterState = ECharacterState.Walk;
                    }
                }
                
                switch (CharacterState)
                {
                    case ECharacterState.Intro :
                        DoIntro();
                        break;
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
                        CharacterState = ECharacterState.Idle;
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


        protected override bool Initialize()
        {
            base.Initialize();
            _character = GetComponent<EnemyBase>();
            _initX = ControlledCharacter.transform.position.x;
            return true;
        }

        protected override void Awake()
        {
            base.Awake();
        }

        protected override void Start()
        {
            base.Start();
            Init();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            CanTick = true;
        }

        protected Coroutine CachedWaitCoroutine;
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

        protected virtual void DoIntro()
        {
            CharacterState = ECharacterState.Idle;
        }
        
        protected virtual void DoIdle()
        {
            if (CharacterASC.HasTag(EGameplayTag.Ability_Active_Attack))
            {
                return;
            }
            if (ControlledCharacter.CurrentHealth > 0.000001f &&!CharacterASC.HasTag(EGameplayTag.Ability_Active_Hurt) && _character.IsGrounded)
            {
                _character.PlayAnimation("Idle");
            }
            
            // 플레이어가 공격 범위 안에 있을 경우 공격 수행
            if (IsCloseToAttack())
            {
                CharacterState = ECharacterState.Attack;
                return;
            }
            
            // 탐색 범위 안에 플레이어가 들어온 경우 플레이어 추적
            if (FollowTarget != null && Mathf.Abs(FollowTarget.transform.position.x - ControlledCharacter.transform.position.x) <= SearchRange)
            {
                if (!ControlledCharacter.IsOverGroundLimit(FollowTarget.transform.position))
                {
                    isFollowingTarget = true;
                    CharacterState = ECharacterState.Walk;
                    return;
                }
                else
                {
                    isFollowingTarget = false;
                }
            }
            
            // 일정 확률로 정찰 수행 
            int patrolChance = 5;
            int rand = Random.Range(0, 100);
            if (rand <= patrolChance)
            {
                float randPos = Mathf.Clamp(_initX + Random.Range(-2f, 2f),ControlledCharacter.GroundBound.min.x+0.1f,ControlledCharacter.GroundBound.max.x-0.1f) ;
            
                DestX = randPos;
                CharacterState = ECharacterState.Walk;
            }
        }

        protected virtual void DoMove()
        {
            if (CharacterASC.HasTag(EGameplayTag.Ability_Movement))
            {
                return;
            }

            if (!CharacterASC.TryActivateAbilityByTag(EGameplayTag.Ability_Movement_Move))
            {
                CharacterState = ECharacterState.Idle;
            }
            
        }

        protected virtual void DoAttack()
        {
            if (CharacterASC.HasTag(EGameplayTag.Ability_Active_Attack))
            {
                return;
            }

            if (!CharacterASC.TryActivateAbilityByTag(EGameplayTag.Ability_Active_Attack))
            {
                CharacterState = ECharacterState.Idle;
            }
        }
        
        protected virtual void DoDie()
        {
            CharacterASC.TryActivateAbilityByTag(EGameplayTag.Ability_Die);
            CanTick = false;
        }
        
        #endregion
        
        public bool IsCloseToAttack()
        {
            if (FollowTarget == null)
            {
                return false;
            }
            
            bool isCloseX = Mathf.Abs(FollowTarget.transform.position.x - ControlledCharacter.transform.position.x) <= MinAttackRange;
            bool isCloseY = Mathf.Abs(FollowTarget.transform.position.y - ControlledCharacter.transform.position.y) <= MinAttackRange;
            return isCloseX && isCloseY;
        }

        public void FacingToTarget()
        {
            if (FollowTarget != null)
            {
                _character.ForwardDirection = FollowTarget.transform.position.x - ControlledCharacter.transform.position.x > 0 ? 1f : -1f;
            }
        }

        public void OnHit()
        {
            isFollowingTarget = true;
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
                    floatingText.SetTextAndPlay("+"+droppedGold.ToString(),"DropGoldAnim");
                }
            }
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            CanTick = false;
        }
    }
}