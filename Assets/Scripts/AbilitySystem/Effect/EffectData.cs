/*
 * Class: EffectData
 * Author: Yuchan Bae
 * Created: 2024년 4월 18일 목요일
 * Description: 이펙트 효과를 정의하는 데이터
 */

using System.Collections.Generic;
using GameplayTagSystem;
using UnityEngine;

namespace AbilitySystem
{
    [System.Serializable]
    public class EffectData
    {
        // 이펙트 적용 타입
        public EEffectDurationPolicy DurationPolicy;
        // DurationPolicy가 Has Duration일 경우 적용되는 지속시간
        public float Duration;
        // DurationPolicy가 Has Duration 혹은 Infinite일 때 적용되는 시간 간격
        public float Period;
        // Periodic 이펙트의 적용시점 (true : 적용 후 Period가 지난 시점부터, false : 적용 시점부터)
        public bool ExecutePeriodicOnApplication = false;
        // 이펙트 Modifier목록, Modifier하나에 하나의 어트리뷰트 값을 수정 가능
        public List<EffectModifier> Modifiers = new List<EffectModifier>();
        // Has Duration 혹은 Infinite일 때 지속기간 동안 부여할 태그 목록
        public GameplayTagContainer TagsToGrant = new GameplayTagContainer();
        
        public bool IsPeriodic
        {
            get
            {
                return (DurationPolicy != EEffectDurationPolicy.Instant && Period > 0.00001f);
            }
        }
    }
}