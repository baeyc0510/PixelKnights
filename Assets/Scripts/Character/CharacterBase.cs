/*
 * Class: CharacterBase
 * Author: Yuchan Bae
 * Created: 2024년 3월 29일 금요일
 * Description: 모든 캐릭터의 Base 클래스
 */
using System;
using AbilitySystem;
using Controller;
using CustomEvents;
using System.Collections.Generic;
using UI;
using UnityEngine;
using Utils;

namespace Character
{
    public class CharacterSaveData : SaveBase
    {
        
    }
    
    public class CharacterBase : SceneObject, IAbilitySystemInterface
    {
        /** Data */
        [SerializeField] private int _characterId = -1;
        public int CharacterId => _characterId;
        private CharacterData _characterData;
        private CharacterSaveData _saveData;
        
        /** Appearance */
        [Tooltip("FlipX를 하지 않았을 때 캐릭터가 오른쪽을 바라보고 있으면 True로 설정")]
        public bool IsLookingRight = true;
        public SpriteRenderer CharacterSpriteRenderer { get; private set; }
        public Animator CharacterAnimator{ get; private set; }
        // 초기 설정된 Sprite Material
        public Material OriginalMaterial { get; private set; }
        
        public Animator ConditionAnimator { get; private set; }
        
        /** Controller */
        public ControllerBase CharacterController { get; private set; }
        
        /** Movement */
        [HideInInspector]
        public bool CanMove = true;
        public float WalkSpeed = 3.0f;
        public float JumpForce = 5.0f;
        private float _forwardDirection = 1f;
        public bool IsMoving { get; protected set; }

        /// <summary>
        ///  캐릭터가 바라보고 있는 X축 방향 
        /// </summary>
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
                    CharacterSpriteRenderer.flipX = !IsLookingRight;
                }
                else if (value < 0f)
                {
                    CharacterSpriteRenderer.flipX = IsLookingRight;
                }
            }
        }
        
        /** Physics */
        public Rigidbody2D CharacterRigidbody { get; private set; }
        public BoxCollider2D CharacterCollider { get; private set; }
        
        
        /** Meta */
        public bool IsGrounded { get; private set; }
        public bool IsDead { get; private set; } = false;
        
        /** Ability System */
        private AbilitySystemComponent _abilitySystemComponent;

        protected AbilitySystemComponent ASC
        {
            get
            {
                if (_abilitySystemComponent == null)
                {
                    _abilitySystemComponent = gameObject.AddOrGetComponent<AbilitySystemComponent>();
                }

                return _abilitySystemComponent;
            }
        }
        protected AttributeSet Attributes;


        
        protected override bool Initialize()
        {
            if (!base.Initialize())
            {
                return false;
            }
            
            CharacterSpriteRenderer = GetComponent<SpriteRenderer>();
            OriginalMaterial = CharacterSpriteRenderer.material;
            
            CharacterAnimator = GetComponent<Animator>();

            CharacterRigidbody = GetComponent<Rigidbody2D>();
            CharacterCollider = GetComponent<BoxCollider2D>();

            Transform conditionTransform = transform.Find("ConditionSprite");
            if (conditionTransform != null)
            {
                ConditionAnimator = conditionTransform.GetComponent<Animator>();
            }
            
            _abilitySystemComponent = gameObject.AddOrGetComponent<AbilitySystemComponent>();
            Attributes = gameObject.AddOrGetComponent<AttributeSet>();
            
            Attributes.GetAttribute(EAttributeDef.Health).OnAttributeValueChanged += (oldValue, currentValue) =>
            {
                if (currentValue < 0.000001f)
                {
                    Die();
                }
            };

            _characterData = Managers.DataManager.GetCharacterData(_characterId);
            if (_characterData == null)
            {
                return false;
            }

            _saveData = Managers.Gameplay.GetGameState().LoadState<CharacterSaveData>(gameObject, _characterId);
            if (_saveData.IsGameObjectEnabled)
            {
                gameObject.SetActive(true);
            }
        
            if (_saveData.HasDestroyed)
            {
                Destroy(gameObject);
                return false;
            }
            
            InitAttributes();
            return true;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            _saveData.IsGameObjectEnabled = true;
        }
        
        protected virtual void OnDestroy()
        {
            _saveData.HasDestroyed = true;
        }

        protected override void Start()
        {
            base.Start();
            CanMove = true;
            GiveDefaultAbilities();
            if (ConditionAnimator != null)
            {
                ConditionAnimator.gameObject.SetActive(false);    
            }
        }
        
        /// <summary>
        /// DefaultAbilities에 등록된 어빌리티들을 부여
        /// </summary>
        public void GiveDefaultAbilities()
        {
            if (_characterData == null)
            {
                return;
            }
            // 기본 어빌리티셋 등록
            if (_characterData.DefaultAbilities != null)
            {
                foreach (AbilitySpec spec in _characterData.DefaultAbilities.Abilities)
                {
                    ASC.GiveAbility(spec);
                }
            }
        }

        protected void InitAttributes()
        {
            if (_characterData == null)
            {
                return;
            }
            if (_characterData.DefaultAttributes != null)
            {
                ASC.ApplyEffect(_characterData.DefaultAttributes);
            }
        }
        protected virtual void FixedUpdate()
        {
            IsGrounded = CheckIsGround();
            CharacterAnimator.SetBool(_groundedId, IsGrounded);
        }

        /// <summary>
        /// Raycast를 통한 Ground Check
        /// </summary>
        /// <returns>Is Character Grounded</returns>
        protected bool CheckIsGround()
        {
            // BoxCollider2D의 바닥 중심점 위치 계산
            Bounds bounds = CharacterCollider.bounds;
            
            // 아래로 향하는 레이캐스트
            RaycastHit2D hitLeft = Physics2D.Raycast(new Vector2(bounds.min.x,bounds.min.y), Vector2.down, 0.1f, GameplayLibrary.GroundLayer);
            RaycastHit2D hitRight = Physics2D.Raycast(new Vector2(bounds.max.x,bounds.min.y), Vector2.down, 0.1f, GameplayLibrary.GroundLayer);
            RaycastHit2D hit = hitLeft ? hitLeft : hitRight;
            
            if (hit.collider != null)
            {
                // 지면의 Collider의 상단 경계
                float groundMaxY = hit.collider.bounds.max.y;
                // 캐릭터의 Collider 하단 경계
                float characterMinY = bounds.min.y;

                // 캐릭터의 min y가 지면의 max y보다 낮으면 false 반환
                if (characterMinY+0.05f < groundMaxY)
                {
                    return false;
                }
                return true;
            }

            return false; // 레이캐스트가 아무것도 감지하지 못하면 false 반환
        }

        protected virtual void Update()
        {
            IsMoving = Mathf.Abs(CharacterRigidbody.velocity.x) > 0.5f;
            CharacterAnimator.SetBool(_movingId,IsMoving);
            UpdateConditionAbility();
        }

        protected virtual void UpdateConditionAbility()
        {
            if (ASC.HasTag(EGameplayTag.Status_Debuff_Stun))
            {
                ASC.TryActivateAbilityByTag(EGameplayTag.Ability_Debuff_Stun);
            }
        }
        
        /// <summary>
        /// direction 값에 따른 캐릭터 이동
        /// </summary>
        /// <param name="direction"> 이동 방향 </param>
        public virtual void UpdateMove(float direction)
        {
            if (!CanMove)
            {
                return;
            }
            
            if (!Mathf.Approximately(direction, 0f))
            {
                var velocity = CharacterRigidbody.velocity;
                CharacterRigidbody.velocity = Vector2.Lerp(velocity, new Vector2(direction * WalkSpeed, velocity.y),
                    0.3f / Time.fixedDeltaTime * Time.smoothDeltaTime);
            }
            else
            {
                CharacterAnimator.SetBool(_movingId,false);
            }
        }
        
        /// <summary>
        /// Character Animator의 애니메이션 재생
        /// </summary>
        /// <param name="animationName">anim state name</param>
        public virtual void PlayAnimation(string animationName)
        {
            CharacterAnimator.Play(animationName);
        }
        
        /// <summary>
        /// animationName에 해당하는 현재 캐릭터의 애니메이션 길이를 반환
        /// </summary>
        /// <param name="animationName">애니메이션 이름</param>
        /// <returns>애니메이션 길이</returns>
        public float GetAnimationLength(string animationName)
        {
            return CharacterAnimator.GetAnimLength(animationName);
        }
        
        /// <summary>
        /// 애니메이션 재생 여부 확인
        /// </summary>
        /// <param name="animationName">확인할 애니메이션 이름</param>
        /// <returns>애니메이션 재생 여부</returns>
        public bool IsAnimPlaying(string animationName)
        {
            return CharacterAnimator.IsAnimPlaying(animationName);
        }

        public float AttackPower
        {
            get
            {
                return Attributes.AttackPower;
            }
            set
            {
                Attributes.AttackPower = value;
            }
        }
        public float MaxHealth
        {
            get
            {
                return Attributes.MaxHealth;
            }
            set
            {
                Attributes.MaxHealth = value;
            }
        }
        public float CurrentHealth
        {
            get
            {
                return Attributes.Health;
            }
            set
            {
                Attributes.Health = value;
            }
        }
        
        public float KnockbackForce = 1f;
        private static readonly int _groundedId = Animator.StringToHash("IsGrounded");
        private static readonly int _movingId = Animator.StringToHash("IsMoving");

        private float _lastDamagedTime;
        private List<GameObject> _cachedDamageText = new List<GameObject>();

        /// <summary>
        /// 데미지를 "입는" 함수
        /// </summary>
        /// <param name="sourceObject">데미지를 발생시킨 오브젝트</param>
        /// <param name="incomingDamage">데미지 크기</param>
        public virtual void TakeDamage(DamageResult damageResult, SceneObject sourceObject, float incomingDamage, float knockbackForce = 0.0f)
        {
            if (incomingDamage <= 0 || CurrentHealth < 0.000001f)
            {
                return;
            }
            
            CustomEvent hitEvent = ScriptableObject.CreateInstance<CustomEvent>();
            hitEvent.OptionalObject = sourceObject;
            ASC.NotifyEvent(EEventNames.Hit,hitEvent);
            
            float totalDamage = (1.0f - Attributes.Armor / 100.0f) * incomingDamage;
            CurrentHealth -= totalDamage;
            
            if(totalDamage > 0.1f)
            {
                if (damageResult != null)
                {
                    damageResult.DamagedObjects.Add(this);
                    damageResult.DamageCount++;
                }
                
                if (knockbackForce > 0.01f)
                {
                    float knockbackDirection = (sourceObject.transform.position.x - transform.position.x) > 0 ? -1f : 1f;
                    CharacterRigidbody.velocity = Vector2.zero;
                    CharacterRigidbody.AddForce(new Vector2(knockbackDirection,1f) * (knockbackForce * CharacterRigidbody.mass),ForceMode2D.Impulse);    
                }
                
                ASC.TryActivateAbilityByTag(EGameplayTag.Ability_Active_Hurt);

                if (Mathf.Approximately(_lastDamagedTime, Time.time))
                {
                    foreach (GameObject textObj in _cachedDamageText)
                    {
                        if (textObj != null)
                        {
                            textObj.transform.position += new Vector3(0, 0.2f, 0);
                        }
                    }
                }
                else
                {
                    _cachedDamageText.Clear();
                }

                GameObject go = null;
                if (_characterData.CharacterType == ECharacterType.Player)
                {
                    go =Instantiate (GameplayLibrary.GetPlayerController().PlayerDamagePrefab,  transform.position + new Vector3(0,0.5f,0), Quaternion.identity);    
                }
                else
                {
                    go =Instantiate (GameplayLibrary.GetPlayerController().EnemyDamagePrefab,  transform.position + new Vector3(0,0.5f,0), Quaternion.identity);    
                }
                
                if (go.TryGetComponent<UI_FloatingText>(out var floatingText))
                {
                    floatingText.SetTextAndPlay(((int)totalDamage).ToString());
                }

                _lastDamagedTime = Time.time;
                _cachedDamageText.Add(go);
            }
        }

        /// <summary>
        /// 캐릭터 사망 처리, Die 어빌리티를 발동한다.
        /// </summary>
        public virtual void Die()
        {
            if (ASC.HasTag(EGameplayTag.Ability_Die))
            {
                return;
            }
            
            ASC.TryActivateAbility(new AbilitySpec("Die"));
        }

        // ~ Begin AbilitySystemInterface
        public AbilitySystemComponent GetAbilitySystemComponent()
        {
            return ASC;
        }

        public AttributeSet GetAttributeSet()
        {
            return Attributes;
        }
        // ~ End AbilitySystemInterface
        
        // 캐릭터의 컨트롤러 설정
        public void SetController(ControllerBase controller)
        {
            CharacterController = controller;
        }
        
        /// <summary>
        /// 캐릭터 컨트롤러가 T 타입이면 해당 타입으로 반환
        /// </summary>
        /// <typeparam name="T">컨트롤러 타입</typeparam>
        /// <returns>반환된 T타입 컨트롤러, null이 될 수 있음.</returns>
        public T GetController<T>() where T : ControllerBase
        {
            if (CharacterController is T)
            {
                return (T)CharacterController;
            }

            return null;
        }

        /// <summary>
        /// AnimationEvent를 ASC에 전달
        /// </summary>
        public void RouteAnimEventToASC(AnimationEvent animEvent)
        {
            if (ASC == null)
            {
                return;
            }
            
            string eventName = String.Empty;
            
            CustomEvent customEvent = animEvent.objectReferenceParameter as CustomEvent;

            if (customEvent == null)
            {
                customEvent = ScriptableObject.CreateInstance<CustomEvent>();
                customEvent.StringValue = animEvent.stringParameter;
                customEvent.FloatValue = animEvent.floatParameter;
                customEvent.IntValue = animEvent.intParameter;
                customEvent.OptionalObject = animEvent.objectReferenceParameter;
            }
            
            if (customEvent != null)
            {
                eventName = customEvent.EventName;
            }
            
            if (animEvent.stringParameter != null)
            {
                eventName = animEvent.stringParameter;
            }
            
            ASC.NotifyEvent(eventName, customEvent);
        }
    }
}