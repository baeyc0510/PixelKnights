/*
 * Class: ProjectileBase
 * Author: Yuchan Bae
 * Created: 2024년 6월 1일 토요일
 * Description: 투사체 컴포넌트, 주로 VFXComponent와 함께 사용
 */

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Utils;
using VFX;

namespace Projectile
{
    public class ProjectileComponent : SceneObject
    {
        public float LaunchSpeed = 1.0f;
        public float LifeSpan = 10.0f;
        public float MaxDistance = 20.0f;
        public float GravityScale = 0.1f;
        
        public Vector2 Direction { get; private set; }
        public Action<ProjectileComponent, Collider2D> OnTriggerEnter { get; set; }
        public Action<ProjectileComponent, Collider2D> OnTriggerExit { get; set; }

        public VFXComponent VFX { get; private set; }
        public Collider2D Collider { get; private set; }
        public Rigidbody2D Rigidbody { get; private set; }
        
        private SpriteRenderer _spriteRenderer;
        private bool _isLaunched;
        private float _elapsed;
        private Vector2 _initPos;
        
        protected override bool Initialize()
        {
            Collider = gameObject.GetComponent<Collider2D>();
            Collider.isTrigger = true;
            _spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
            VFX = gameObject.GetComponent<VFXComponent>();
            Rigidbody = gameObject.AddOrGetComponent<Rigidbody2D>();
            Rigidbody.gravityScale = GravityScale;
            return base.Initialize();
        }

        protected override void Start()
        {
            base.Start();
            gameObject.layer = LayerMask.NameToLayer("Projectile");
        }

        /// <summary>
        /// Direction 벡터로 발사
        /// </summary>
        /// <param name="direction"></param>
        public void Launch(Vector2 direction)
        {
            ChangeDirection(direction);
            _isLaunched = true;
            _initPos = gameObject.transform.position;
            if (VFX != null)
            {
                VFX.Activate();
            }
        }

        /// <summary>
        /// 발사체의 방향 변경
        /// </summary>
        /// <param name="newDirection"></param>
        public void ChangeDirection(Vector2 newDirection)
        {
            Direction = newDirection;
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            OnTriggerEnter?.Invoke(this,other);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            OnTriggerExit?.Invoke(this,other);
        }

        private void Update()
        {
            Translate();
        }
        
        
        private void Translate()
        {
            if (_isLaunched)
            {
                _elapsed += Time.deltaTime;

                if (_elapsed > LifeSpan || Vector2.Distance(_initPos, transform.position) > MaxDistance)
                {
                    Destroy(gameObject);
                    return;
                }

                Rigidbody.velocity = Direction.normalized * LaunchSpeed;
                
                float angle = Mathf.Atan2(Direction.y, Direction.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0, 0, angle);
                _spriteRenderer.flipY = Direction.x < 0;
            }
        }
    }
}