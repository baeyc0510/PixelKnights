/*
 * Class: EffectDefinition
 * Author: Yuchan Bae
 * Created: 2024년 8월 13일 화요일
 * Description: Scriptable Object for EffectData 
 */

using UnityEngine;

namespace AbilitySystem.Effect
{
    [CreateAssetMenu(fileName = "Effect", menuName = "AbilitySystem/Effect", order = 0)]
    public class EffectDefinition : ScriptableObject
    {
        public EffectData Data;
    }
}