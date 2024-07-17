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

        var datas = Managers.SaveManager.GetAllData();

        for(int i = 0; i < _enables.Count; i++)
        {

            var enable = _enables[i];
            enable.Enable = datas.Datas.Count > i;

        }
        
    }

    public void Select(int idx)
    {

        Managers.QuestManager.SaveQuest();
        Managers.SaveManager.SelectChange(idx);
        Managers.QuestManager.Load();
        SceneManager.LoadScene(_loadScene);

    }

}
