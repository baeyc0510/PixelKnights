using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_EnemyHealthBar : UIBase
{
    private RectTransform _healthBarTransform;
    public float currentHealth = 50f;
    public float maxHealth = 100f;

    private void Awake()
    {
        _healthBarTransform = GetComponent<RectTransform>();
    }
    
    void LateUpdate()
    {
        float ratio = currentHealth / maxHealth;
        _healthBarTransform.localScale = new Vector3(ratio, 1, 1);
    }
}
