using System.Collections;
using UnityEngine;

namespace Character
{
    public enum ECharacterState
    {
        None,
        Idle,
        Walk,
        Jump,
        Attack
    }
    public class CharacterBase : MonoBehaviour
    {
        // Appearance
        public SpriteRenderer sprite { get; private set; }
        public Animator animator{ get; private set; }
        
        // Movement
        public bool CanMove = false;
        public float WalkSpeed = 200.0f;
        public float JumpForce = 10.0f;
        private bool _isGrounded = false;
        private float _forwardDirection = 1f;
        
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
                    sprite.flipX = false;
                }
                else if (value < 0f)
                {
                    sprite.flipX = true;
                }
            }
        }
        public bool IsGrounded
        {
            get
            {
                return _isGrounded;
            }
            set
            {
                if (value == true && CharacterState == ECharacterState.Jump)
                {
                    CharacterState = ECharacterState.Idle;
                }

                _isGrounded = value;
            }
        }
        
        // Physics
        private Rigidbody2D _rigidbody;
        private BoxCollider2D _collider;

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
                if (_characterState != value)
                {
                    _characterState = value;
                    UpdateState();
                }
            }
        }
        
        // Meta
        private LayerMask _groundLayer;
        
        protected virtual void Awake()
        {
            sprite = GetComponent<SpriteRenderer>();
            animator = GetComponent<Animator>();

            _rigidbody = GetComponent<Rigidbody2D>();
            _collider = GetComponent<BoxCollider2D>();

            int groundIndex = LayerMask.NameToLayer("Ground");
            _groundLayer = 1 << groundIndex;

            ForwardDirection = sprite.flipX ? -1f : 1f;
        }

        protected virtual void Start()
        {
            CanMove = true;
        }
        protected virtual void FixedUpdate()
        {
            IsGrounded = CheckIsGround();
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
            }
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
                _rigidbody.velocity = new Vector2(direction * WalkSpeed * Time.deltaTime, _rigidbody.velocity.y);
            }
        }

        // 기본 점프 함수
        public void Jump()
        {
            _rigidbody.AddForce(Vector2.up*JumpForce,ForceMode2D.Impulse);
        }
        
        // waitTime만큼 기다린 후 CharacterState를 returnState로 변경
        public void WaitAndReturnToState(float waitTime, ECharacterState returnState)
        {
            if (returnState == ECharacterState.None)
            {
                returnState = ECharacterState.Idle;
            }
            StartCoroutine(CoWaitAndReturnToState(waitTime,returnState));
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
            }
            else
            {
                CharacterState = returnState;
            }
            CanMove = true;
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
    }
}