using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(EnableComponent))]
public class SettingUI_FullScreenButtonComponent : UIElementComponent
{

    protected override void Awake()
    {

        base.Awake();

        GetComponent<EnableComponent>().Enable = Managers.SaveManager.Data.FullScreen;

    }

}
