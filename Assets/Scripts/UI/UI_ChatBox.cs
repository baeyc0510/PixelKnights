/*
 * Class: UI_ChatBox
 * Author: Yuchan Bae
 * Created: 2024년 8월 17일 토요일
 * Description: (Write DESCRIPTION)
 */

using Character.NPC;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class UI_ChatBox : UIBase
    {
        [SerializeField] private TextElement _content;
        private Coroutine _task;
        private Image _image;

        protected override void Awake()
        {
            base.Awake();
            _image = GetComponent<Image>();
            _image.enabled = false;
        }

        private void Update()
        {
            UpdateImageVisibility();
        }

        private void OnEnable()
        {
            UpdateImageVisibility();
        }

        private void UpdateImageVisibility()
        {
            if (_image != null)
            {
                if (String.IsNullOrEmpty(_content.CurrentText))
                {
                    _image.enabled = false;
                }
                else
                {
                    _image.enabled = true;
                }
            }
        }

        public void SetNpcChatAndPlay(NPCChat npcChat)
        {
            if (npcChat == null)
            {
                gameObject.SetActive(false);
                return;
            }
            
            // 게임 오브젝트를 활성화
            gameObject.SetActive(true);

            // 대화 코루틴 시작
            if (_task != null)
            {
                StopCoroutine(_task);
            }
            _task = StartCoroutine(CoDisplayChatContents(npcChat));
        }

        private IEnumerator CoDisplayChatContents(NPCChat npcChat)
        {
            foreach (var chatContent in npcChat.Contents)
            {
                _content.Text = chatContent.Content;
                _content.ShowText();
                // 다음 content로 넘어가기 전에 현재 텍스트가 완전히 출력될 때까지 대기
                while (!_content.IsTextCompleted)
                {
                    yield return null; // 텍스트가 완료될 때까지 매 프레임 대기
                }

                // 텍스트가 완료되었으므로 잠시 대기
                yield return new WaitForSeconds(1.0f);
            }

            // UI를 비활성화
            yield return new WaitForSeconds(1.0f); // 비활성화 전에 잠시 대기
            gameObject.SetActive(false);
            // 모든 대화가 끝나면 초기화
            _content.Text = string.Empty;
        }
    }
}