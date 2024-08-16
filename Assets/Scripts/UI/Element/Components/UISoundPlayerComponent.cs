/*
 * Class: UISoundPlayerComponent
 * Author: 최대원
 * Created: 2024년 5월 29일 수요일
 * Description: UI사운드 관리 컴포넌트
 */

using Sound;
using UI;
using UnityEngine;
using UnityEngine.EventSystems;
using Utils;

public class UISoundPlayerComponent : UIElementComponent
{

    [SerializeField] private string _soundName;

    protected override void Awake()
    {
        base.Awake();

        UI_EventHandler.BindEvent(Element.gameObject,HandleMouseDown,EUIEventType.PointerDown);
    }

    private void HandleMouseDown(PointerEventData evt)
    {
        PointerEventData.InputButton inputBtn = evt.button;
        Managers.SoundManager.PlaySound(AddressTable.SoundAddress(_soundName), ESoundType.SFX, false, true);
    }


    private void OnDestroy()
    {
        UI_EventHandler eventHandler = gameObject.AddOrGetComponent<UI_EventHandler>();
        
        if(Element != null)
        {
            eventHandler.OnPointerDownHandler -= HandleMouseDown;
        }
    }

}
