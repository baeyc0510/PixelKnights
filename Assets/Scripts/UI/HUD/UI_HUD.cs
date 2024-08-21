using System;
using TMPro;

namespace UI
{
    public class UI_HUD : UIBase
    {
        public UI_Vital Vital;
        public UI_SkillHUD SkillHUD;
        
        protected override void Awake()
        {
            transform.SetParent(UIBase.Root.transform);
        }

        private void Start()
        {
            gameObject.SetActive(true);
        }
    }
}