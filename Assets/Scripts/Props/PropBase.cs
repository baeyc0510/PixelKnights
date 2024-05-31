/*
 * Class: PropBase
 * Author: Yuchan Bae
 * Created: 2024년 4월 30일 화요일
 * Description: (Write DESCRIPTION)
 */

using System;
using UnityEngine;
using Utils;

namespace Props
{
    public class PropBase : SceneObject
    {
        public SpriteRenderer PropSpriteRenderer { get; private set; }
        public BoxCollider2D PropCollider { get; private set; }

        protected override bool Initialize()
        {
            base.Initialize();
            PropSpriteRenderer = GetComponent<SpriteRenderer>();
            if (PropSpriteRenderer != null)
            {
                PropSpriteRenderer.sortingOrder = (int)EDefaultOrders.Props;    
            }

            PropCollider = GetComponent<BoxCollider2D>();
            PropCollider.isTrigger = true;

            gameObject.layer = LayerMask.NameToLayer("Interaction");
            return true;
        }

        protected override void Awake()
        {
            base.Awake();
        }
    }
}