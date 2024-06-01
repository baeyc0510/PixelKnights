/*
 * Class: FeedbackPlayer
 * Author: 최대원
 * Created: 2024/06/01
 * Description: 피드백 플레이어
 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FeedbackPlayer : MonoBehaviour
{

    [SerializeField] private List<FeedbackBase> _feedbacks = new List<FeedbackBase>();

    private void Awake()
    {
        
        for(int i = 0; i < _feedbacks.Count; i++)
        {

            _feedbacks[i] = _feedbacks[i].Clone(this);

        }

    }

    /// <summary>
    /// 피드백 재생
    /// </summary>
    public void PlayFeedback()
    {

        foreach(var feedback in _feedbacks)
        {

            feedback.PlayFeedback();

        }

    }

}
