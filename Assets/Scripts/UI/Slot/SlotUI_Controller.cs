using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SlotUI_Controller : UIElement
{

    [SerializeField] private List<EnableComponent> _enables;
    [SerializeField] private string _loadScene;

    private void OnEnable()
    {

        var saveFiles = Managers.SaveManager.GetSaveFiles();

        for(int i = 0; i < _enables.Count; i++)
        {
            var enable = _enables[i];
            enable.Enable = saveFiles.GameSaves.Count > i;
        }
        
    }

    public void Select(int idx)
    {
        Managers.SaveManager.SelectChange(idx);
        SceneManager.LoadScene(_loadScene);
    }

}
