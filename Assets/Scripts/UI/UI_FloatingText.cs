using TMPro;
using UnityEngine;

namespace UI
{
    public class UI_FloatingText : MonoBehaviour
    {
        private TMP_Text _floatingText = null;
        private Animator _textAnimator = null;
        private MeshRenderer _meshRenderer = null;
        private float animLength = 0f;
        private void Awake()
        {
            _floatingText = GetComponent<TMP_Text>();
        
            _meshRenderer = GetComponent<MeshRenderer>();
            _meshRenderer.enabled = false;
        
            _textAnimator = GetComponent<Animator>();
            _textAnimator.enabled = false;

            animLength = GameplayLibrary.GetAnimLength(_textAnimator, "FloatingTextAnim");
        }
        
        public void SetTextAndPlay(string text)
        {
            SetText(text);
            _meshRenderer.enabled = true;
            _textAnimator.enabled = true;
            Destroy(gameObject,animLength);
        }
    
        public void SetText(string text)
        {
            _floatingText.text = text;
        }
        
    }
}
