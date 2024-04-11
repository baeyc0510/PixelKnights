/*
 * Class: UI_EnemyHealthBar
 * Author: Yuchan Bae
 * Created: 2024년 3월 30일 일요일
 * Description: 몬스터의 데미지 표시를 위한 UI
 */
using UnityEngine;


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
