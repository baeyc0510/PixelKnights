/*
 * Class: UI_SlideBar
 * Author: Yuchan Bae
 * Created: 2024년 4월 1일 월요일
 * Description: 체력바 등의 UI를 위한 SlideBar 클래스
 */
using UnityEngine.UI;

public class UI_SlideBar : UIBase
{
    private Image _image;
    
    public float currentValue = 50f;
    public float maxValue = 50f;
    
    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    private void LateUpdate()
    {
        float ratio = currentValue / maxValue;
        _image.fillAmount = ratio;
    }
}
