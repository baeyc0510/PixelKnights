/*
 * Class: FeedbackBase
 * Author: 최대원
 * Created: 2024/06/01
 * Description: 피드백의 배이스
 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class FeedbackBase : ScriptableObject
{

    protected FeedbackPlayer _owner;

    /// <summary>
    /// 피드백 복사
    /// </summary>
    /// <returns>복사된 피드백</returns>
    public virtual FeedbackBase Clone(FeedbackPlayer owner)
    {

        var clone = Instantiate(this);
        clone._owner = owner;
        clone.Init();

        return clone;

    }

    /// <summary>
    /// 피드백이 초기화
    /// </summary>
    protected virtual void Init() { }

    /// <summary>
    /// 피드백 재생
    /// </summary>
    public abstract void PlayFeedback();

    protected Coroutine StartCoroutine(IEnumerator routine)
    {

        if (_owner == null) return null;

        return _owner.StartCoroutine(routine);

    }

    protected void StopCoroutine(IEnumerator routine)
    {

        _owner.StopCoroutine(routine);

    }

}
