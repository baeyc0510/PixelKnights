using UnityEngine;


[CreateAssetMenu(fileName = "AbilityObject", menuName = "AbilitySystem/AbilityCreator", order = 0)]
public class AbilityCreatorBase : ScriptableObject
{
    public string ParentClass;
    public string AbilityName;
    public Sprite AbilityIcon;
}

