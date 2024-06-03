/*
 * Class: BlinkFeedback
 * Author: 최대원
 * Created: 2024/06/01
 * Description: 블링크 피드백
 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Feedback/Blink")]
public class BlinkFeedback : FeedbackBase
{

    private readonly int HASH_TINT = Shader.PropertyToID("_StrongTintFade");

    [SerializeField] private float _duration;

    private SpriteRenderer _ownerSpriteRenderer;

    protected override void Init()
    {

        _ownerSpriteRenderer = _owner.GetComponent<SpriteRenderer>();

    }

    public override void PlayFeedback()
    {

        StartCoroutine(BlinkCo());

    }

    private IEnumerator BlinkCo()
    {

        _ownerSpriteRenderer.material.SetFloat(HASH_TINT, 1);
        yield return new WaitForSeconds(_duration);
        _ownerSpriteRenderer.material.SetFloat(HASH_TINT, 0);

    }

}
