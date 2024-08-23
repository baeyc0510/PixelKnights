/*
 * Class: EnemyBase
 * Author: Yuchan Bae
 * Created: 2024년 3월 29일 금요일
 * Description: 모든 적대 캐릭터의 Base 클래스
 */

using Controller.AI;
using CustomEvents;
using Interaction;
using System;
using System.Collections.Generic;
using UnityEngine;
using Utils;

namespace Character.Enemy
{
    public class EnemyBase : CharacterBase, IEnemyInterface
    {
        public Bounds GroundBound { get; private set; }
        
        /** EnemyInterface */
        public int GetDropGold()
        {
            if (Data != null)
            {
                return Data.EnemyDropGold;
            }
            return 0;
        }

        /** MonoBehaviour Interface */
        protected override void Start()
        {
            base.Start();

            // BoxCollider2D의 바닥 중심점 위치 계산
            Bounds bounds = CharacterCollider.bounds;
            Vector2 characterColliderBottomCenter = new Vector2(bounds.center.x, bounds.min.y);
            // 아래로 향하는 레이캐스트
            RaycastHit2D hit = Physics2D.Raycast(characterColliderBottomCenter, Vector2.down, 1.5f, GameplayLibrary.GroundLayer);

            if (hit.collider != null)
            {
                GroundBound = hit.collider.bounds;
            }
        }

        private void LateUpdate()
        {
            Vector2 currentPos = CharacterRigidbody.position;
            if (currentPos.x > GroundBound.max.x)
            {
                CharacterRigidbody.velocity = new Vector2(0.0f, CharacterRigidbody.velocity.y);
                CharacterRigidbody.position = new Vector2(GroundBound.max.x,currentPos.y);
            }
            else if (transform.position.x < GroundBound.min.x)
            {
                CharacterRigidbody.velocity = new Vector2(0.0f, CharacterRigidbody.velocity.y);
                CharacterRigidbody.position = new Vector2(GroundBound.min.x, currentPos.y);
            }
        }

        /** CharacterBase Interface */
        public override void TakeDamage(DamageResult damageResult, SceneObject sourceObject, float incomingDamage, float knockbackForce = 0)
        {
            base.TakeDamage(damageResult, sourceObject, incomingDamage, knockbackForce);

            if (CharacterController is AIController aic)
            {
                aic.OnHit();
            }
        }
        
        
        /** EnemyBase Interface */
        public bool IsOverGroundLimit(Vector2 position)
        {
            if (position.x > GroundBound.max.x || position.x  < GroundBound.min.x)
            {
                return true;
            }

            return false;
        }
    }
}