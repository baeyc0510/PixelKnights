/*
* Class: QuestSequence
* Author: 최대원
* Created: 2024년 7월 17일 수요일
* Description: 퀘스트 흐름 관리 클래스
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class QuestSequence : MonoBehaviour
{

    [field:SerializeField] public UnityEvent SequnceEndEvent { get; private set; }
    [SerializeField] private List<QuestEvent> _events = new();
    private bool _isEndSeq = false;

    //Debug
    private void Start()
    {

        StartSequence();

    }

    public void StartSequence()
    {

        StartCoroutine(RunSequence());

    }

    private void TranslateSequence(QuestEvent @event)
    {

        switch (@event.eventType)
        {
            case QuestEventType.Talk:
                {


                    TalkSystem.Instance.StartTalking(() =>
                    {

                        EndQuestEvent();

                    }, @event.eventData as TalkDataSO);

                break;
                }
            case QuestEventType.Receive:
                break;
        }

    }

    public void EndQuestEvent()
    {

        _isEndSeq = true;

    }

    private IEnumerator RunSequence()
    {

        foreach(var item in _events)
        {

            TranslateSequence(item);

            yield return new WaitUntil(() => _isEndSeq);

            _isEndSeq = false;
            SequnceEndEvent?.Invoke();

            yield return null;

        }

    }


    [System.Serializable]
    public class QuestEvent
    {

        public QuestEventType eventType;
        public Object eventData;
        public UnityEvent extraEvent;

    }

    public enum QuestEventType
    {

        Talk,
        Receive,

    }

}
