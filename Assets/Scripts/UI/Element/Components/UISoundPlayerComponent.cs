/*
 * Class: UISoundPlayerComponent
 * Author: 최대원
 * Created: 2024년 5월 29일 수요일
 * Description: UI사운드 관리 컴포넌트
 */

using Sound;
using UnityEngine;
using UnityEngine.EventSystems;

public class UISoundPlayerComponent : UIElementComponent
{

    [SerializeField] private string _soundName;

    protected override void Awake()
    {

        base.Awake();

        Element.OnMouseDown += HandleMouseDown;

    }

    private void HandleMouseDown(PointerEventData.InputButton inputBtn)
    {

        Managers.SoundManager.PlaySound(AddressTable.SoundAddress(_soundName), ESoundType.SFX, false, true);

    }


    private void OnDestroy()
    {
        
        if(Element != null)
        {

            Element.OnMouseDown -= HandleMouseDown;

        }

    }

}
