using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetPos : MonoBehaviour
{

    private Vector3 _pos;

    private void Awake()
    {
        
        _pos = transform.position;

    }

    private void OnEnable()
    {
        
        transform.position = _pos;

    }

}
