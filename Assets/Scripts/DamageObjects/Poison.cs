/*
 * Class: Poison
 * Author: Yuchan Bae
 * Created: 2024년 5월 11일 토요일
 * Description: 독 장판 오브젝트의 컴포넌트, 장판 위의 플레이어에게 데미지를 가하고 데미지 텍스트를 표시함
 */

using AbilitySystem;
using AbilitySystem.Effect;
using System;
using UI;
using UnityEngine;
using Utils;

namespace DamageObjects
{
    public class Poison : SceneObject
    {
        public EffectDefinition PoisonEffect;
        public GameObject PoisonDamagePrefab;
        
        private AbilitySystemComponent _targetASC;
        private EffectHandle _effectHandle;
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (PoisonEffect == null)
            {
                return;
            }
            
            if (other.CompareTag("Player"))
            {
                if (_targetASC != null && _effectHandle.IsValid())
                {
                    _targetASC.RemoveEffect(_effectHandle);
                }

                if (other.TryGetComponent<AbilitySystemComponent>(out _targetASC))
                {
                    _effectHandle = _targetASC.ApplyEffect(PoisonEffect.Data);
                    _targetASC.BindCallbackToEffectExecute(_effectHandle,OnApplyDamage);
                }
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                if (_targetASC == null)
                {
                    other.TryGetComponent<AbilitySystemComponent>(out _targetASC);
                }
                
                _targetASC.RemoveEffect(_effectHandle);
            }
        }

        private void OnApplyDamage(EffectModifier modifier)
        {
            if (_targetASC == null || _targetASC.HasTag(EGameplayTag.Ability_Die))
            {
                return;
            }
            
            if (modifier.AttributeDef == EAttributeDef.Health)
            {
                int magnitude = (int)modifier.GetMagnitude(_targetASC.GetAttributeSet());
                if (magnitude > 0.0f)
                {
                    return;
                }

                int damage = Mathf.Abs(magnitude);
                
                UI_FloatingText floatingText = GameplayLibrary.SpawnFloatingText(PoisonDamagePrefab, _targetASC.transform.position+new Vector3(0.0f,0.2f,0.0f), damage.ToString());
                
            }
        }

        private void OnDestroy()
        {
            if (_targetASC != null)
            {
                _targetASC.RemoveEffect(_effectHandle);
            }
        }
    }
}