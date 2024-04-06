/*
 * Class: CharacterBase
 * Author: Yuchan Bae
 * Created: 2024년 3월 29일 금요일
 * Description: 모든 캐릭터의 Base 클래스
 */
using System;
using System.Collections;
using AbilitySystem;
using Controller;
using UI;
using UnityEngine;
using Utils;
namespace Character
{
    public enum ECharacterState
    {
        None,
        Idle,
        Walk,
        Jump,
        Attack,
        Hurt,
        Die
    }
    public class CharacterBase : SceneObject, IAbilitySystemInterface
    {
        // Appearance
        public SpriteRenderer CharacterSprite { get; private set; }
        public Animator CharacterAnimator{ get; private set; }
        
        // Controller
        public ControllerBase CharacterController { get; private set; }
        
        // Movement
        [HideInInspector]
        public bool CanMove = true;
        public float WalkSpeed = 50.0f;
        public float JumpForce = 5.0f;
        protected float forwardDirection = 1f;
        
        //Temp
        protected bool isJumping = false;
        public bool IsJumping => isJumping;
        
        
        public float ForwardDirection
        {
            get
            {
                return forwardDirection;
            }
            set
            {
                // direction 값에 따른 캐릭터 방향 조정

                if (!CanMove)
                {
                    return;
                }

                forwardDirection = value;
            
                if (value > 0f)
                {
                    CharacterSprite.flipX = _flipped;
                }
                else if (value < 0f)
                {
                    CharacterSprite.flipX = !_flipped;
                }
            }
        }
        
        // Physics
        protected Rigidbody2D characterRigidbody;
        protected BoxCollider2D characterCollider;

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
                    UpdateState();
                }
            }
        }
        // 현재 CharacterState에 따른 애니메이션 재생
        protected virtual void UpdateState()
        {
            switch (CharacterState)
            {
                case ECharacterState.Idle :
                    CharacterAnimator.Play("Idle");
                    break;
                case ECharacterState.Attack :
                    CharacterAnimator.Play("Attack1");
                    break;
                case ECharacterState.Walk :
                    CharacterAnimator.Play("Walk");
                    break;
                case ECharacterState.Jump :
                    CharacterAnimator.Play("Jump");
                    break;
                case ECharacterState.Hurt :
                    CharacterAnimator.Play("Hurt");
                    break;
                case ECharacterState.Die :
                    CharacterAnimator.Play("Die");
                    break;
            }
        }
        
        // Meta
        protected LayerMask _groundLayer;
        public bool IsGrounded { get; private set; } = false;
        protected LayerMask _creatureLayer;
        protected bool _flipped = false;

        
        //Ability System
        protected AbilitySystemComponent ASC;
        [SerializeField] protected AbilitySet DefaultAbilities;
        
        protected virtual void Awake()
        {
            CharacterSprite = GetComponent<SpriteRenderer>();
            CharacterAnimator = GetComponent<Animator>();

            characterRigidbody = GetComponent<Rigidbody2D>();
            characterCollider = GetComponent<BoxCollider2D>();

            int groundIndex = LayerMask.NameToLayer("Ground");
            _groundLayer = 1 << groundIndex;

            int creatureIndex = LayerMask.NameToLayer("Creature");
            _creatureLayer = 1 << creatureIndex;

            _flipped = CharacterSprite.flipX;

            ASC = gameObject.AddOrGetComponent<AbilitySystemComponent>();
            InitAbilitySystemComponent(this);
        }

        protected virtual void Start()
        {
            CanMove = true;
            
            // 기본 어빌리티셋 등록
            if (DefaultAbilities != null)
            {
                foreach (var spec in DefaultAbilities.Abilities)
                {
                    ASC.GiveAbility(spec);
                }
            }
        }
        protected virtual void FixedUpdate()
        {
            IsGrounded = CheckIsGround();
        }

        protected virtual void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.CompareTag("Ground"))
            {
                if (isJumping)
                {
                    isJumping = false;
                }
                if (GameplayLibrary.IsAnimPlaying(CharacterAnimator, "Jump"))
                {
                    CharacterState = ECharacterState.Idle;
                }
            }
        }

        protected virtual void OnCollisionExit2D(Collision2D other)
        {
            if (isJumping && other.gameObject.CompareTag("Ground"))
            {
                CharacterState = ECharacterState.Jump;
            }
        }

        // Raycast를 통한 Ground Check
        protected bool CheckIsGround()
        {
            // BoxCollider2D의 바닥 중심점 위치 계산
            Vector2 characterColliderBottomCenter = new Vector2(characterCollider.bounds.center.x, characterCollider.bounds.min.y);
            // OverlapCircle을 사용하여 지면 체크
            return Physics2D.OverlapCircle(characterColliderBottomCenter, 0.1f, _groundLayer);
        }
        
     
        
        // direction 값에 따른 캐릭터 이동
        public virtual void UpdateMove(float direction)
        {
            if (!CanMove)
            {
                return;
            }
            
            //rigidbody의 물리 계산이므로 FixedDeltaTime 사용
            if (!Mathf.Approximately(direction, 0f))
            {
                characterRigidbody.velocity = new Vector2(direction * WalkSpeed * Time.fixedDeltaTime, characterRigidbody.velocity.y);
            }
        }

        // 기본 점프 함수
        public virtual bool CanJump
        {
            get
            {
                return IsGrounded;
            }
        }
        public virtual void Jump()
        {
            if (CanJump)
            {
                characterRigidbody.AddForce(Vector2.up * JumpForce * characterRigidbody.mass, ForceMode2D.Impulse);
                isJumping = true;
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
            if (returnState == ECharacterState.Idle)
            {
                if (IsGrounded)
                {
                    CharacterState = ECharacterState.Idle;
                }
                else
                {
                    CharacterState = ECharacterState.Jump;
                }

                CanMove = true;
            }
            else
            {
                CharacterState = returnState;
            }
        }

        public void PlayAnimation(string animationName)
        {
            CharacterAnimator.Play(animationName);
        }
        
        // animationName에 해당하는 현재 캐릭터의 애니메이션 길이를 반환
        public float GetAnimationLength(string animationName)
        {
            return GameplayLibrary.GetAnimLength(CharacterAnimator, animationName);
        }
     
        // AbilitySystem 추가시 삭제
        
        public float AttackDelay = 0f;
        public float AttackRange = 1f;
        public float AttackPower = 10f;
        private float _currentHealth = 100f;
        public float MaxHealth = 100f;
        public float KnockbackForce = 1f;
        public GameObject FloatingTextPrefab = null;

        public virtual void PlayAttack()
        {
            // 이미 공격중인 상태이거나 Hurt 재생 중에는 실행하지 않음
            if (CharacterState == ECharacterState.Attack || CharacterState == ECharacterState.Hurt)
            {
                return;
            }
            CanMove = false;
            CharacterState = ECharacterState.Attack;
            WaitAndReturnToState(GetAnimationLength("Attack1")+AttackDelay,ECharacterState.Idle);
        }
        public virtual void Attack()
        {
           // 공격 판정
           string targetTag = gameObject.CompareTag("Player") ? "Enemy" : "Player";
           Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position + ForwardDirection*new Vector3(0.5f, 0, 0), AttackRange / 2,_creatureLayer);

           foreach (var enemy in hitEnemies)
           {
               if (enemy.gameObject.CompareTag(targetTag))
               {
                   enemy.gameObject.GetComponent<CharacterBase>()?.TakeDamage(gameObject, AttackPower);
                   
                   GameObject go = Instantiate(FloatingTextPrefab,  enemy.gameObject.transform.position + new Vector3(0,0.5f,0), Quaternion.identity);
                   go.GetComponent<UI_FloatingText>().SetTextAndPlay(AttackPower.ToString());
               }
           }
        }

        public delegate void OnHealthChangedSignature(float value);
        public OnHealthChangedSignature OnHealthChanged;

        public float CurrentHealth
        {
            get
            {
                return _currentHealth;
            }
            set
            {
                _currentHealth = Mathf.Clamp(value, 0f, MaxHealth);
                OnHealthChanged?.Invoke(_currentHealth);
                if (value <= 0.000001f)
                {
                    Die();
                }
            }
        }
        
        // 데미지를 "입는" 함수
        public virtual void TakeDamage(GameObject sourceObject, float incomingDamage)
        {
            if (incomingDamage <= 0)
            {
                return;
            }
            
            CurrentHealth = CurrentHealth - incomingDamage;

            float knockbackDirection = (sourceObject.transform.position.x - transform.position.x) > 0 ? -1f : 1f;
            characterRigidbody.velocity = Vector2.zero;
            characterRigidbody.AddForce(new Vector2(knockbackDirection,1f) *KnockbackForce * characterRigidbody.mass,ForceMode2D.Impulse);

            if(CurrentHealth > 0)
            {
                ASC.ActivateAbility(new AbilitySpec("Hurt"));
            }
        }

        public virtual void Die()
        {
            if (CharacterState == ECharacterState.Die)
            {
                return;
            }
            Debug.Log(this.name + " Is Dead");

            if(CachedWaitCoroutine != null)
            { 
                StopCoroutine(CachedWaitCoroutine); 
            }
            CharacterState = ECharacterState.Die;
            CanMove = false;
            Destroy(gameObject,3f);
        }

        public AbilitySystemComponent GetAbilitySystemComponent()
        {
            return ASC;
        }

        public void InitAbilitySystemComponent(CharacterBase ownerCharacter)
        {
            ASC.Init(this);
        }

        public void SetController(ControllerBase controller)
        {
            CharacterController = controller;
        }
        
        public T GetController<T>() where T : ControllerBase
        {
            if (CharacterController is T)
            {
                return (T)CharacterController;
            }

            return null;
        }

        public void RouteAnimEventToASC(AnimationEvent animEvent)
        {
            if (ASC == null)
            {
                return;
            }
            
            string eventName = String.Empty;
            CustomEvent customEvent = null;

            if (animEvent.objectReferenceParameter != null)
            {
                customEvent = animEvent.objectReferenceParameter as CustomEvent;
                eventName = customEvent?.EventName;
            }
            
            if (animEvent.stringParameter != null)
            {
                eventName = animEvent.stringParameter;
            }
            
            ASC.BroadcastWaitEvents(eventName,customEvent);
        }
    }
}