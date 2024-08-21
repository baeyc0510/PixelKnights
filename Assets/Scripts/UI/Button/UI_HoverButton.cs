/*
 * Class: UI_HoverButton
 * Author: Yuchan Bae
 * Created: 2024년 8월 19일 월요일
 * Description: 마우스 Hover 이벤트가 있는 버튼의 이미지 변경과 사운드 처리
 */

using Sound;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Utils;

namespace UI
{
    public class UI_HoverButton : UIBase
    {
        private Image _image; 
        [SerializeField] private Sprite _pointerEnterImage;
        [SerializeField] private Sprite _pointerExitImage;
        [SerializeField] private ESoundName _hoverSound = ESoundName.UI_Hover;

        protected override void Awake()
        {
            base.Awake();
            _image = gameObject.AddOrGetComponent<Image>();
            if (_pointerExitImage != null)
            {
                _image.sprite = _pointerExitImage;
            }
            UI_EventHandler.BindEvent(gameObject,(OnPointerEnter),EUIEventType.PointerEnter);
            UI_EventHandler.BindEvent(gameObject,(OnPointerExit),EUIEventType.PointerExit);
        }

        private void OnPointerEnter(PointerEventData evt)
        {
            if (_pointerEnterImage != null)
            {
                _image.sprite = _pointerEnterImage;
            }
            Managers.SoundManager.PlaySound(_hoverSound);
        }
        private void OnPointerExit(PointerEventData evt)
        {
            if (_pointerExitImage != null)
            {
                _image.sprite = _pointerExitImage;
            }
        }
    }
}