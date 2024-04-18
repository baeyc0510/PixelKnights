using AbilitySystem;
using UnityEngine;
using Utils.GameplayTags;


[CreateAssetMenu(fileName = "AbilityObject", menuName = "AbilitySystem/AbilityCreator", order = 0)]
public class AbilityCreatorBase : ScriptableObject
{
    public string ParentClass;
    public string AbilityName;
    public Sprite AbilityIcon;
    public string AbilityDescription;
    public EAbilityActivationType AbilityType = EAbilityActivationType.Active;
    public GameplayTagContainer AbilityTags = new GameplayTagContainer();
    public GameplayTagContainer BlockAbilityTags = new GameplayTagContainer();
    public GameplayTagContainer CancelAbilityTags = new GameplayTagContainer();
    public EAbilityInstancingPolicy InstancingPolicy = EAbilityInstancingPolicy.InstancePerActivation;
}

