/*
 * Class: OutlineFeedback
 * Author: 최대원
 * Created: 2024/06/01
 * Description: 피격 윤곽선 피드백
 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Feedback/Outline")]
public class OutlineFeedback : FeedbackBase
{

    [SerializeField] private float _duration;

    private SpriteRenderer _ownerSpriteRenderer;
    private GameObject _outLineObject;

    protected override void Init()
    {
        
        _ownerSpriteRenderer = _owner.GetComponent<SpriteRenderer>();
        _outLineObject = Managers.AssetManager.GetLoadedAsset<GameObject>("OutLineObject");

    }

    public override void PlayFeedback()
    {

        StartCoroutine(DestroyCo());

    }

    private IEnumerator OutLineCo(GameObject outlineObj)
    {

        var renderer = outlineObj.GetComponent<SpriteRenderer>();

        while(true)
        {

            renderer.sprite = _ownerSpriteRenderer.sprite;
            renderer.flipX = _ownerSpriteRenderer.flipX;
            yield return null;

        }

    }

    private IEnumerator DestroyCo()
    {

        var obj = Instantiate(_outLineObject, _owner.transform);

        Managers.Gameplay.StartCorutione(OutLineCo(obj), obj);

        yield return new WaitForSeconds(_duration);

        Destroy(obj);

    }

}
