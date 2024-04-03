using UnityEngine;

public class Managers : MonoBehaviour
{
    public static bool Initialized { get; set; } = false;
    private static Managers _instance;
    public static Managers Instance
    {
        get { Init();
            return _instance;
        }
    }

    private Manager_UI _uiManager = new Manager_UI();
    private Manager_Object _objManager = new Manager_Object();
    
    public static Manager_UI UIManager
    {
        get { return Instance?._uiManager; }
    }

    public static Manager_Object ObjectManager
    {
        get { return Instance?._objManager; }
    }
    
    public static void Init()
    {
        if (_instance == null)
        {
            GameObject go = GameObject.Find("@Managers");
            if (go == null)
            {
                go = new GameObject { name = "@Managers" };
                go.AddComponent<Managers>();
            }
            DontDestroyOnLoad(go);
            _instance = go.GetComponent<Managers>();
        }
    }
}