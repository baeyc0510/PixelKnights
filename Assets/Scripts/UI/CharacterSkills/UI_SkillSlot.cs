
using AbilitySystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class UI_SkillSlot : UIBase
    {
        private AbilityActivationInfo _skillInfo;
        public Image SlotImage;
        public Image SkillImage;
        public Image CoolDownImage;
        public TMP_Text CoolTimeText;

        private void Awake()
        {
            
        }

        public void SetSkill(AbilityActivationInfo skillInfo)
        {
            if (skillInfo != null)
            {
                Debug.Log(skillInfo.Ability.AbilityName);
                _skillInfo = skillInfo;
                SkillImage.sprite = skillInfo.Ability?.Icon;
            }
        }

        private void LateUpdate()
        {
            if (_skillInfo?.Ability != null)
            {
                if (_skillInfo.CoolDownDuration > 0)
                {
                    CoolDownImage.fillAmount = _skillInfo.CoolTimeRemaining / _skillInfo.CoolDownDuration;
                }

                if (_skillInfo.CoolTimeRemaining > 0.000001f)
                {
                    CoolTimeText.text = ((int)_skillInfo.CoolTimeRemaining).ToString();
                }
                else
                {
                    CoolTimeText.text = string.Empty;
                }
            }
        }
    }
}