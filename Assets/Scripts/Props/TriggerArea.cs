/*
 * Class: TriggerArea
 * Author: Yuchan Bae
 * Created: 2024년 5월 13일 월요일
 * Description: BoxCollider Trigger 영역 컴포넌트
 */

using System;
using UnityEngine;

namespace Props
{
    public class TriggerArea : PropBase
    {
        public Action<Collider2D> OnTriggerEnter;
        public Action<Collider2D> OnTriggerExit;
        
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            OnTriggerEnter?.Invoke(other);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            OnTriggerExit?.Invoke(other);
        }
    }
}