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

    private UIManager _uiManager = new UIManager();

    public static UIManager UI
    {
        get { return Instance?._uiManager; }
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