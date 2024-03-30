using System;
using System.Collections;
using Character;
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
        private float _attackRange = 1f;
        private float _searchRagne = 5f;
        private Coroutine _updateAICoroutine;
        public float TickRate = 0.1f;
        private bool _canTick = false;
        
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
        }
        
        protected virtual void FixedUpdate()
        {
            _character.UpdateMove(_moveDirection);
        }

        protected IEnumerator CoUpdateAI()
        {
            while (true)
            {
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

        protected virtual void DoIdle()
        {
            // 일정 확률로 정찰 수행 
            int patrolChance = 10;
            int rand = Random.Range(0, 100);
            if (rand <= patrolChance)
            {
                _destX = _initX + Random.Range(-3f, 3f);
                _character.CharacterState = ECharacterState.Walk;
                return;
            }
            
            // 탐색 범위 안에 플레이어가 들어온 경우 플레이어를 향해 이동
            if (_target != null && Mathf.Abs(_target.transform.position.x - transform.position.x) <= _searchRagne)
            {
                _destX = _target.transform.position.x;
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
            else if (destRange < 0)  // 타겟이 왼쪽에 있을 경우
            {
                _moveDirection = -1f;
            }
            
            // 타겟을 바라보도록 방향 조정
            if (_moveDirection * _character.ForwardDirection < 0)
            {
                _character.ForwardDirection = _moveDirection;
            }
            
            // 플레이어가 공격 범위 안에 있을 경우 공격 수행
            if (_target != null && Mathf.Abs(_target.transform.position.x - transform.position.x) <= _attackRange)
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
            // 이미 공격중인 상태면 바로 종료
            if (_character.CharacterState == ECharacterState.Attack)
            {
                return;
            }
            _character.CanMove = false;
            _character.CharacterState = ECharacterState.Attack;
            _character.WaitAndReturnToState(_character.GetAnimationLength("Attack1"),ECharacterState.Idle);
        }
        
    }
}