/*
 * Class: ProjectileBase
 * Author: Yuchan Bae
 * Created: 2024년 6월 1일 토요일
 * Description: (Write DESCRIPTION)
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
        public float FallSpeed = 0.0f;
        public float LifeSpan = 100.0f;
        public float MaxDistance = 100.0f;
        
        public Vector2 Direction { get; private set; }
        public Action<ProjectileComponent, Collider2D> OnTriggerEnter { get; set; }
        public Action<ProjectileComponent, Collider2D> OnTriggerExit { get; set; }

        public VFXComponent VFX;

        public Collider2D Collider { get; private set; }

        private List<SpriteRenderer> _sprites;
        private bool _isLaunched;
        private float _elapsed;
        private Vector2 _initPos;
        private Transform _target;
        private Vector2 _cachedDirection = new Vector2();
        
        protected override bool Initialize()
        {
            Collider = gameObject.AddOrGetComponent<Collider2D>();
            Collider.isTrigger = true;
            _sprites = gameObject.GetComponentsInChildren<SpriteRenderer>().ToList();
            return base.Initialize();
        }

        protected override void Start()
        {
            base.Start();
            gameObject.layer = LayerMask.NameToLayer("VFX");
        }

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

        public void ChangeDirection(Vector2 newDirection)
        {
            Direction = newDirection;
            VFX.VFXRenderer.flipX = newDirection.x < 0;
        }

        public void SetTarget(Transform target)
        {
            _target = target;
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

        protected virtual void Translate()
        {
            if (_isLaunched)
            {
                _elapsed += Time.deltaTime;

                if (_elapsed > LifeSpan || Vector2.Distance(_initPos, transform.position) > MaxDistance)
                {
                    Destroy(gameObject);
                    return;
                }

                Vector2 direction = _cachedDirection;
                
                if (_target != null)
                {
                    Vector2 toTarget = _target.position - transform.position;
                    if (Direction.x * toTarget.x > 0)
                    {
                        direction = new Vector2(toTarget.normalized.x, Direction.y) +  (Vector2.down*FallSpeed);
                    }
                }
                else
                {
                    direction = (Direction) + (Vector2.down*FallSpeed);    
                }

                _cachedDirection = direction;

                Vector2 velocity = direction.normalized * LaunchSpeed;
                
                transform.Translate(velocity * Time.deltaTime);

                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

                transform.rotation = Quaternion.Euler(0,0,angle);
            }
        }
    }
}