/*
 * Class: Projectile
 * Author: Yuchan Bae
 * Created: 2024년 8월 29일 목요일
 * Description: (Write DESCRIPTION)
 */

using Character;
using System;
using UnityEngine;

namespace Projectile
{
    public class Projectile : SceneObject
    {
        private string _targetTag;
        private string _sourceTag;
        private Vector3 _direction;
        private float _damage;
        private float _maxRange;
        private Vector3 _startPosition;

        protected override void Awake()
        {
            base.Awake();
            gameObject.layer = LayerMask.NameToLayer("Projectile");
        }

        private void Update()
        {
            // 발사체를 이동
            transform.Translate(_direction * Time.deltaTime);
            // 시작 위치에서의 거리 계산
            float distanceTravelled = Vector3.Distance(_startPosition, transform.position);
            // 최대 거리를 넘어갔는지 확인
            if (distanceTravelled >= _maxRange)
            {
                Destroy(gameObject); // 최대 거리를 넘어가면 오브젝트 파괴
            }
        }
        
        public void Init(string targetTag, Vector3 direction, float damage, float maxRange)
        {
            _targetTag = targetTag;
            _sourceTag = targetTag == "Enemy" ? "Player" : "Enemy";
            _direction = direction;
            _damage = damage;
            _maxRange = maxRange;

            Vector3 from = direction.x > 0 ? Vector3.right : Vector3.left;
            transform.rotation = Quaternion.FromToRotation(from, direction);
            _startPosition = transform.position;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(_sourceTag))
            {
                return;
            }
            if (other.CompareTag(_targetTag))
            {
                if (other.gameObject.TryGetComponent(out CharacterBase character))
                {
                    character.TakeDamage(null,this,_damage);
                }
                
                Destroy(gameObject);
            }
        }
    }
}