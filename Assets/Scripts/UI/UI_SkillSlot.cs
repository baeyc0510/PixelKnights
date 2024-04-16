using System;
using AbilitySystem;
using AbilitySystem.Ability;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class UI_SkillSlot : UIBase
    {
        private AbilityActivationInfo _skillInfo;
        private Image _slotImage;
        private Image _skillImage;
        private Image _coolDownImage;
        private TMP_Text _coolTimeText;

        private void Awake()
        {
            _slotImage = GetChildComponent<Image>("Image_SkillSlot");
            _skillImage = GetChildComponent<Image>("Image_Skill");
            _coolDownImage = GetChildComponent<Image>("Image_CoolDown");
            _coolTimeText = GetChildComponent<TMP_Text>("Text_CoolTime");
        }

        public void SetSkill(AbilityActivationInfo skillInfo)
        {
            if (skillInfo != null)
            {
                _skillInfo = skillInfo;
                _skillImage.sprite = skillInfo.Ability?.Icon;
            }
        }

        private void LateUpdate()
        {
            if (_skillInfo?.Ability != null)
            {
                if (_skillInfo.CoolDownDuration > 0)
                {
                    _coolDownImage.fillAmount = _skillInfo.CoolTimeRemaining / _skillInfo.CoolDownDuration;
                }

                if (_skillInfo.CoolTimeRemaining > 0.000001f)
                {
                    _coolTimeText.text = ((int)_skillInfo.CoolTimeRemaining).ToString();
                }
                else
                {
                    _coolTimeText.text = string.Empty;
                }
            }
        }
    }
}