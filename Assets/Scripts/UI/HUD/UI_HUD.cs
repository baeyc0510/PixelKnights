using System;
using TMPro;

namespace UI
{
    public class UI_HUD : UIBase
    {
        public UI_Vital Vital;
        public UI_SkillHUD SkillHUD;
        
        private void Awake()
        {
            transform.SetParent(UIBase.Root.transform);
        }
    }
}