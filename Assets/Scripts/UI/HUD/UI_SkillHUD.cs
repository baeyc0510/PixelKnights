using AbilitySystem;
using System.Collections.Generic;
using UnityEngine;
using Utils;

namespace UI
{
    public class UI_SkillHUD : UIBase
    {
        public List<UI_SkillSlot> SkillSlots = new List<UI_SkillSlot>();

        public void Init(List<AbilityActivationInfo> skillInfos)
        {
            for (int i = 0; i < skillInfos.Count; i++)
            {
                if (SkillSlots.IsValidIndex(i) && skillInfos[i] != null)
                {
                    SkillSlots[i].SetSkill(skillInfos[i]);
                }
            }
        }
    }
}