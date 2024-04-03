using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameplayTags", menuName = "AbilitySystem/GameplayTags")]
public class GameplayTagBase : ScriptableObject
{
    [SerializeField]
    public List<string> Tags = new List<string>();
}
