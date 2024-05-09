using AbilitySystem;
using System.Collections.Generic;
using UnityEngine;
using Utils;

namespace UI
{
    public class UI_SkillHUD : UIBase
    {
        public List<UI_SkillSlot> SkillSlots;

        public void Init(List<AbilityActivationInfo> skillInfos)
        {
            for (int i = 0; i < skillInfos.Count; i++)
            {
                if (SkillSlots.IsValidIndex(i) && skillInfos[i] != null)
                {
                    Debug.Log("SetSkill"+i);
                    Debug.Log(skillInfos[i].Ability.AbilityName);
                    SkillSlots[i].SetSkill(skillInfos[i]);
                }
            }
        }
    }
}