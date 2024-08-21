/*
 * Class: ItemTypes
 * Author: Yuchan Bae
 * Created: 2024년 4월 18일 목요일
 * Description: (Write DESCRIPTION)
 */

using AbilitySystem;
using AbilitySystem.Effect;
using System.Collections.Generic;
using UnityEngine;

namespace Item
{
    public enum EItemGroup
    {
        None,
        Equipment,
        Consumable,
        Quest,
        Miscellaneous
    }
    public enum EItemType
    {
        None,
        Weapon,
        Armor_Head,
        Armor_Top,
        Armor_Shoes,
        ForceArtifact,
        ProtectionArtifact,
        VigorArtifact,
        Consumable,
    }


}