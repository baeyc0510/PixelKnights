/*
 * Class: VFXComponent
 * Author: Yuchan Bae
 * Created: 2024년 4월 15일 월요일
 * Description: VFX 오브젝트의 애니메이션 활성화 및 오브젝트 파괴 등을 관리
 */

using CustomEvents;
using UnityEngine;
using Utils;
namespace VFX
{
    public class VFXComponent : InitBase
    {
        public SpriteRenderer VFXRenderer { get; private set; }
        public Animator VFXAnimator { get; private set; }

        protected override bool Initialize()
        {
            base.Initialize();
            VFXRenderer = gameObject.GetComponent<SpriteRenderer>();
            VFXAnimator = gameObject.GetComponent<Animator>();

            if (VFXRenderer is null || VFXAnimator is null)
            {
                GameplayLibrary.Destroy(gameObject);
            }

            gameObject.layer = LayerMask.NameToLayer("VFX");
            VFXRenderer.sortingOrder = (int)EDefaultOrders.VFX;
            gameObject.SetActive(false);
            return true;
        }

        /// <summary>
        /// VFX를 활성화하고 VFX 스프라이트의 애니메이션이 재생된다.
        /// </summary>
        /// <param name="destoryOnFinished">true일 경우 애니메이션이 종료되면 오브젝트를 파괴</param>
        /// <param name="hasLifeSpan">true일 경우 lifeSpan값에 해당하는 시간이 지나면 오브젝트 파괴</param>
        /// <param name="lifeSpan">오브젝트의 생명 주기</param>
        public void Activate(bool destroyOnFinished = false, bool hasLifeSpan = false, float lifeSpan = 0.0f)
        {
            gameObject.SetActive(true);
            
            
            if (destroyOnFinished)
            {
                // destoryOnFinished true이면 애니메이션 재생후 게임오브젝트 삭제
                
                AnimatorStateInfo stateInfo = VFXAnimator.GetCurrentAnimatorStateInfo(0);
                float animationLength = stateInfo.length;
                this.WaitSeconds(animationLength, (() =>
                {
                    Destroy(gameObject);
                }));
            }
            else if (hasLifeSpan)
            {
                // hasLifeSpan true이면 lifeSpan 이후 게임오브젝트 삭제
                
                this.WaitSeconds(lifeSpan, (() =>
                {
                    Destroy(gameObject);
                }));
            }
        }

        /// <summary>
        /// VFX 애니메이터의 클립 전환
        /// </summary>
        /// <param name="state">Animation clip name</param>
        /// <param name="destroyOnFinished">true면 애니메이션 종료 후 VFX컴포넌트가 부착된 오브젝트 파괴</param>
        public void ChangeAnimState(string state,bool destroyOnFinished = false)
        {
            if (VFXAnimator != null)
            {
                VFXAnimator.Play(state);
                if (destroyOnFinished)
                {
                    this.WaitSeconds(VFXAnimator.GetAnimLength(state), (() =>
                    {
                        Destroy(gameObject);
                    }));
                }    
            }
        }
        
        /// <summary>
        /// 애니메이션 이벤트를 통해 CustomEvent를 트리거
        /// </summary>
        /// <param name="customEvent">CustomEvent to trigger</param>
        public void TriggerAnimEvent(CustomEvent customEvent)
        {
            if (customEvent != null)
            {
                customEvent.TriggerEvent();
            }
        }
    }
}