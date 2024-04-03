/*
 * Class: UI_FloatingText
 * Author: Yuchan Bae
 * Created: 2024년 3월 30일 일요일
 * Description: 데미지 표시 등 플로팅 애니메이션이 적용된 UI 클래스
 */
using TMPro;
using UnityEngine;

namespace UI
{
    public class UI_FloatingText : MonoBehaviour
    {
        private TMP_Text _floatingText = null;
        private Animator _textAnimator = null;
        private MeshRenderer _meshRenderer = null;
        private RectTransform _rectTransform = null;
        private void Awake()
        {
            _floatingText = GetComponent<TMP_Text>();
        
            _meshRenderer = GetComponent<MeshRenderer>();
            _meshRenderer.enabled = false;
        
            _textAnimator = GetComponent<Animator>();
            _textAnimator.enabled = false;
            

            _rectTransform = GetComponent<RectTransform>();
            
        }
        
        public void SetTextAndPlay(string text, string animationName = "FloatingTextAnim")
        {
            SetText(text);
            _meshRenderer.enabled = true;
            _textAnimator.enabled = true;
            
            _textAnimator.Play(animationName);
            float animLength = GameplayLibrary.GetAnimLength(_textAnimator, animationName);
            Destroy(gameObject,animLength);
        }
    
        public void SetText(string text)
        {
            _floatingText.text = text;
        }
        
        public void SetColor(Color newColor)
        {
            _floatingText.faceColor = newColor;
        }
    }
}
