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
        public bool IsDead { get; private set; } = false;
        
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
        public Rigidbody2D CharacterRigidbody { get; private set; }
        public BoxCollider2D CharacterCollider { get; private set; }
        
        
        // Meta
        
        public bool IsGrounded { get; private set; } = false;
        
        protected bool _flipped = false;

        
        //Ability System
        protected AbilitySystemComponent ASC;
        [SerializeField] protected AbilitySet DefaultAbilities;
        
        protected virtual void Awake()
        {
            CharacterSprite = GetComponent<SpriteRenderer>();
            CharacterAnimator = GetComponent<Animator>();

            CharacterRigidbody = GetComponent<Rigidbody2D>();
            CharacterCollider = GetComponent<BoxCollider2D>();
            
            _flipped = CharacterSprite.flipX;

            ASC = gameObject.AddOrGetComponent<AbilitySystemComponent>();
            InitAbilitySystemComponent(this);
        }

        protected virtual void Start()
        {
            CanMove = true;
            
        }

        public void GiveDefaultAbilities()
        {
            // 기본 어빌리티셋 등록
            if (DefaultAbilities != null)
            {
                foreach (var spec in DefaultAbilities.Abilities)
                {
                    ASC.GiveAbility(spec);
                }
            }
        }
        public bool IsMoving = false;
        protected virtual void FixedUpdate()
        {
            IsGrounded = CheckIsGround();
            CharacterAnimator.SetBool("IsGrounded", IsGrounded);
            IsMoving = Mathf.Abs(CharacterRigidbody.velocity.x) > 0.01;
        }

        private bool _isEnteredGround = false;
        protected virtual void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.CompareTag("Ground"))
            {
                _isEnteredGround = true;
            }
        }

        protected virtual void OnCollisionExit2D(Collision2D other)
        {
            if (other.gameObject.CompareTag("Ground"))
            {
                _isEnteredGround = false;
            }
        }

        // Raycast를 통한 Ground Check
        protected bool CheckIsGround()
        {
            // BoxCollider2D의 바닥 중심점 위치 계산
            Vector2 characterColliderBottomCenter = new Vector2(CharacterCollider.bounds.center.x, CharacterCollider.bounds.min.y);
            // OverlapCircle을 사용하여 지면 체크
            return Physics2D.OverlapCircle(characterColliderBottomCenter, 0.1f, Managers.GroundLayer);
        }

        private void Update()
        {
          
            CharacterAnimator.SetBool("IsMoving",IsMoving);
        }

        // direction 값에 따른 캐릭터 이동
        public virtual void UpdateMove(float direction)
        {
            if (!CanMove)
            {
                return;
            }
            
            if (!Mathf.Approximately(direction, 0f))
            {
                CharacterRigidbody.velocity = new Vector2(direction * WalkSpeed * Time.fixedDeltaTime, CharacterRigidbody.velocity.y);
            }
            else
            {
                CharacterAnimator.SetBool("IsMoving",false);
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

        public bool IsAnimPlaying(string animationName)
        {
            return GameplayLibrary.IsAnimPlaying(CharacterAnimator, animationName);
        }
        // AbilitySystem 추가시 삭제
        
        public float AttackDelay = 0f;
        public float AttackRange = 1f;
        public float AttackPower = 10f;
        private float _currentHealth = 100f;
        public float MaxHealth = 100f;
        public float KnockbackForce = 1f;
        public GameObject FloatingTextPrefab = null;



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
                    IsDead = true;
                }
            }
        }
        
        // 데미지를 "입는" 함수
        public virtual void TakeDamage(SceneObject sourceObject, float incomingDamage)
        {
            if (incomingDamage <= 0 || IsDead)
            {
                return;
            }
            
            CurrentHealth = CurrentHealth - incomingDamage;

            float knockbackDirection = (sourceObject.transform.position.x - transform.position.x) > 0 ? -1f : 1f;
            CharacterRigidbody.velocity = Vector2.zero;
            CharacterRigidbody.AddForce(new Vector2(knockbackDirection,1f) *KnockbackForce * CharacterRigidbody.mass,ForceMode2D.Impulse);

            if(CurrentHealth > 0)
            {
                ASC.ActivateAbility(new AbilitySpec("Hurt"));
            }
            
            GameObject go = Instantiate (FloatingTextPrefab,  transform.position + new Vector3(0,0.5f,0), Quaternion.identity);
            go.GetComponent<UI_FloatingText>().SetTextAndPlay(incomingDamage.ToString());
        }

        public virtual void Die()
        {
            if (ASC.HasTag(EGameplayTag.Ability_Die))
            {
                return;
            }
            
            ASC.ActivateAbility(new AbilitySpec("Die"));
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