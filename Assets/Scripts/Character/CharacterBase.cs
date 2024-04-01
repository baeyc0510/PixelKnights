using System;
using System.Collections;
using UI;
using UnityEngine;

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
    public class CharacterBase : MonoBehaviour
    {
        // Appearance
        protected SpriteRenderer sprite { get; private set; }
        protected Animator animator{ get; private set; }
        
        // Movement
        [HideInInspector]
        public bool CanMove = true;
        public float WalkSpeed = 50.0f;
        public float JumpForce = 5.0f;
        protected bool _isJumping = false;
        protected float _forwardDirection = 1f;
        
        public float ForwardDirection
        {
            get
            {
                return _forwardDirection;
            }
            set
            {
                // direction 값에 따른 캐릭터 방향 조정

                if (!CanMove)
                {
                    return;
                }

                _forwardDirection = value;
            
                if (value > 0f)
                {
                    sprite.flipX = _flipped;
                }
                else if (value < 0f)
                {
                    sprite.flipX = !_flipped;
                }
            }
        }

        
        // Physics
        protected Rigidbody2D _rigidbody;
        protected BoxCollider2D _collider;

        // State
        private ECharacterState _characterState = ECharacterState.None;
        public ECharacterState CharacterState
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
        
        // Meta
        protected LayerMask _groundLayer;
        public bool IsGrounded { get; private set; } = false;
        protected LayerMask _creatureLayer;
        protected bool _flipped = false;
        protected virtual void Awake()
        {
            sprite = GetComponent<SpriteRenderer>();
            animator = GetComponent<Animator>();

            _rigidbody = GetComponent<Rigidbody2D>();
            _collider = GetComponent<BoxCollider2D>();

            int groundIndex = LayerMask.NameToLayer("Ground");
            _groundLayer = 1 << groundIndex;

            int creatureIndex = LayerMask.NameToLayer("Creature");
            _creatureLayer = 1 << creatureIndex;

            _flipped = sprite.flipX;
        }

        protected virtual void Start()
        {
            CanMove = true;
        }
        protected virtual void FixedUpdate()
        {
            IsGrounded = CheckIsGround();
        }

        protected virtual void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.CompareTag("Ground"))
            {
                if (_isJumping)
                {
                    _isJumping = false;
                }
                if (IsAnimPlaying("Jump"))
                {
                    CharacterState = ECharacterState.Idle;
                }
            }
        }

        protected virtual void OnCollisionExit2D(Collision2D other)
        {
            if (_isJumping && other.gameObject.CompareTag("Ground"))
            {
                CharacterState = ECharacterState.Jump;
            }
        }

        // Raycast를 통한 Ground Check
        protected bool CheckIsGround()
        {
            // BoxCollider2D의 바닥 중심점 위치 계산
            Vector2 colliderBottomCenter = new Vector2(_collider.bounds.center.x, _collider.bounds.min.y);
            // OverlapCircle을 사용하여 지면 체크
            return Physics2D.OverlapCircle(colliderBottomCenter, 0.1f, _groundLayer);
        }
        
        // 현재 CharacterState에 따른 애니메이션 재생
        protected virtual void UpdateState()
        {
            switch (CharacterState)
            {
                case ECharacterState.Idle :
                    animator.Play("Idle");
                    break;
                case ECharacterState.Attack :
                    animator.Play("Attack1");
                    break;
                case ECharacterState.Walk :
                    animator.Play("Walk");
                    break;
                case ECharacterState.Jump :
                    animator.Play("Jump");
                    break;
                case ECharacterState.Hurt :
                    animator.Play("Hurt");
                    break;
                case ECharacterState.Die :
                    animator.Play("Die");
                    break;
            }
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
                _rigidbody.velocity = new Vector2(direction * WalkSpeed * Time.fixedDeltaTime, _rigidbody.velocity.y);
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
                _rigidbody.AddForce(Vector2.up * JumpForce * _rigidbody.mass, ForceMode2D.Impulse);
                _isJumping = true;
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
        
        // animationName에 해당하는 현재 캐릭터의 애니메이션 길이를 반환
        public float GetAnimationLength(string animationName)
        {
            // 애니메이션 클립 길이를 반환
            RuntimeAnimatorController ac = animator.runtimeAnimatorController;
            foreach (AnimationClip clip in ac.animationClips)
            {
                if (clip.name == animationName)
                {
                    return clip.length;
                }
            }
            return 0;
        }

        public bool IsAnimPlaying(string animationName)
        {
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            return stateInfo.IsName(animationName);
            //int animationHash = Animator.StringToHash("Base Layer." + animationName);
            //return stateInfo.shortNameHash == animationHash;
        }
        #region Temp
        // AbilitySystem 추가시 삭제
        
        public float AttackDelay = 0f;
        public float AttackRange = 1f;
        public float AttackPower = 10f;
        private float _currentHealth = 100f;
        public float MaxHealth = 100f;
        public float KnockbackForce = 1f;
        public GameObject FloatingTextPrefab = null;

        public void PlayAttack()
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
                   
                   GameObject floatingText = Instantiate(FloatingTextPrefab,  enemy.gameObject.transform.position + new Vector3(0,0.5f,0), Quaternion.identity);
                   floatingText.GetComponent<UI_FloatingText>().SetTextAndPlay(AttackPower.ToString());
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
        
        public virtual void TakeDamage(GameObject sourceObject, float incomingDamage)
        {
            CurrentHealth = CurrentHealth - incomingDamage;

            float knockbackDirection = (sourceObject.transform.position.x - transform.position.x) > 0 ? -1f : 1f; 
            _rigidbody.AddForce(new Vector2(knockbackDirection,1f) *KnockbackForce * _rigidbody.mass,ForceMode2D.Impulse);

            if(CurrentHealth > 0)
            {
                // Hurt 애니메이션 재생
                WaitAndReturnToState(GetAnimationLength("Hurt"), ECharacterState.Idle);
            }
        }

        public void Die()
        {
            if (CharacterState == ECharacterState.Die)
            {
                return;
            }
            Debug.Log(this.name + "Is Dead");

            if(CachedWaitCoroutine != null)
            { 
                StopCoroutine(CachedWaitCoroutine); 
            }
            CharacterState = ECharacterState.Die;
            CanMove = false;
            Destroy(gameObject,3f);
        }
        
        #endregion Temp
    }
}