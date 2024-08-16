/*
 * Class: UI_FloatingText
 * Author: Yuchan Bae
 * Created: 2024년 3월 30일 일요일
 * Description: 데미지 표시 등 플로팅 애니메이션이 적용된 UI 클래스
 */
using TMPro;
using UnityEngine;
using Utils;
namespace UI
{
    public class UI_FloatingText : UIElement
    {
        public TMP_Text FloatingText { get; private set; }
        private Animator _textAnimator = null;
        private MeshRenderer _meshRenderer = null;
        protected override void Awake()
        {
            base.Awake();
            FloatingText = GetComponentInChildren<TMP_Text>();
        
            _meshRenderer = GetComponentInChildren<MeshRenderer>();
            _meshRenderer.enabled = false;
        
            _textAnimator = GetComponentInChildren<Animator>();
            _textAnimator.enabled = false;
        }
        
        public void SetTextAndPlay(string text, string animationName = "FloatingTextAnim")
        {
            SetText(text);
            _meshRenderer.enabled = true;
            _textAnimator.enabled = true;
            
            _textAnimator.Play(animationName);
            float animLength = _textAnimator.GetAnimLength(animationName);
            Destroy(gameObject,animLength);
        }

        public void PlayAnimation(string animationName = "FloatingTextAnim")
        {
            _textAnimator.Play(animationName);
        }
    
        public void SetText(string text)
        {
            FloatingText.text = text;
        }
        
        public void SetColor(Color newColor)
        {
            FloatingText.faceColor = newColor;
        }
    }
}
