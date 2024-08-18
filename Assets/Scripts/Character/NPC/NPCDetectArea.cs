
/*
 * Class: NPCDectectArea
 * Author: Yuchan Bae
 * Created: 2024년 8월 18일 일요일
 * Description: (Write DESCRIPTION)
 */

using System;
using UnityEngine;
using Utils;

namespace Character.NPC
{
    public class NPCDetectArea : MonoBehaviour
    {
        private BoxCollider2D _collider;
        private NPCBase _npcBase;
        private void Awake()
        {
            _collider = gameObject.AddOrGetComponent<BoxCollider2D>();
            _collider.isTrigger = true;
            _npcBase = transform.parent.GetComponent<NPCBase>();
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                _npcBase.ShowChatBox();
            }
        }
    }
}