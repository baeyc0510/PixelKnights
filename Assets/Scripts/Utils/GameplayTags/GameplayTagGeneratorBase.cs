/*
 * Class: GameplayTagGeneratorBase
 * Author: Yuchan Bae
 * Created: 2024년 4월 3일 수요일
 * Description: GameplayTagsGenerator 생성을 위한 ScriptableObject
 */
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "GameplayTags", menuName = "AbilitySystem/GameplayTags", order = 0)]
public class GameplayTagGeneratorBase : ScriptableObject
{
    public List<string> Tags = new List<string>();
}
