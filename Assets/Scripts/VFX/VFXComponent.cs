using System;
using Unity.VisualScripting;
using UnityEngine;
using Utils;
namespace VFX
{
    public class VFXComponent : MonoBehaviour
    {
        public SpriteRenderer VFXRenderer { get; private set; }
        public Animator VFXAnimator { get; private set; }
        
        private void Awake()
        {
            VFXRenderer = gameObject.GetComponent<SpriteRenderer>();
            VFXAnimator = gameObject.GetComponent<Animator>();

            if (VFXRenderer == null || VFXAnimator == null)
            {
                GameplayLibrary.Destroy(gameObject);
            }
            
            gameObject.SetActive(false);
        }

        public void Init(Vector3 scale, int orderInLayer)
        {
            
        }

        public void Activate(bool destoryOnFinished = false, bool hasLifeSpan = false, float lifeSpan = 0.0f)
        {
            gameObject.SetActive(true);
            
            // destoryOnFinished true 애니메이션 재생후 게임오브젝트 삭제

            if (destoryOnFinished)
            {
                AnimatorStateInfo stateInfo = VFXAnimator.GetCurrentAnimatorStateInfo(0);
                float animationLength = stateInfo.length;
                this.WaitSeconds(animationLength, (() =>
                {
                    GameplayLibrary.Destroy(gameObject);
                }));
            }
            
            
        }
    }
}