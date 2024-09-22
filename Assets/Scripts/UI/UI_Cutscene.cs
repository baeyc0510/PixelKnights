/*
 * Class: UI_Cutscene
 * Author: Yuchan Bae
 * Created: 2024년 9월 22일 일요일
 * Description: (Write DESCRIPTION)
 */

using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;

namespace UI
{
    [System.Serializable]
    public struct CutsceneFrame
    {
        public Sprite CutsceneImage;
        public string CutsceneText;
        public float Duration;
    }
    
    public class UI_Cutscene : UIBase
    {
        [SerializeField] private Image _image;
        [SerializeField] private TMP_Text _text;
        [SerializeField] private List<CutsceneFrame> _frames = new List<CutsceneFrame>();
        [SerializeField] private string _nextSceneName;

        private Coroutine _fadeCoroutine;

        private void Start()
        {
            StartCutscene();
        }

        public void StartCutscene()
        {
            StartCoroutine(CoPlayCutscene());
        }

        IEnumerator CoPlayCutscene()
        {
            foreach (var frame in _frames)
            {
                _image.sprite = frame.CutsceneImage;
                _text.text = frame.CutsceneText;
                
                if (_fadeCoroutine != null)
                {
                    StopCoroutine(_fadeCoroutine);
                }
                _fadeCoroutine = StartCoroutine(CoPlayAnimation());
                yield return new WaitForSeconds(frame.Duration);
            }

            Addressables.LoadSceneAsync(_nextSceneName);
        }

        IEnumerator CoPlayAnimation()
        {
            // 이미지의 초기 색상 가져오기
            Color newColor = Color.white;
            
            float currentTime = 0f;

            newColor.a = 0f;
            _image.color = newColor;
            _text.color = newColor;
            
            // 0.3초 동안 알파 값을 0에서 1로 부드럽게 변경
            while (currentTime < 0.3f)
            {
                // 경과 시간 비율 계산
                currentTime += Time.deltaTime;
                float alpha = Mathf.Clamp01(currentTime / 0.3f);

                // 알파 값을 적용
                newColor.a = alpha;
                _image.color = newColor;
                _text.color = newColor;
                
                // 다음 프레임까지 대기
                yield return null;
            }

            // 전환이 완료된 후 알파 값을 정확히 1로 설정
            newColor.a = 1f;
            _image.color = newColor;
            _text.color = newColor;
        }
    }
}