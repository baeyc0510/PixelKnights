using UnityEngine;
using UnityEngine.SceneManagement;

namespace Scene
{
    public class MainScene : MonoBehaviour
    {
        private bool _loaded = false;
        // Start is called before the first frame update
        void Start()
        {
            if (!_loaded)
            {
                Managers.AssetManager.LoadAllAsync<Object>("PreLoad", (key, count, totalCount) =>
                {
                    Debug.Log($"{key} {count}/{totalCount}");

                    if (count == totalCount)
                    {
                        _loaded = true;

                        
                        Managers.SaveManager.LoadData();
                        Managers.SoundManager.Init();
                        Managers.ItemManager.Init();

                        Managers.DataManager.LoadAllData((_, _, _) =>
                        {

                            Managers.QuestManager.Load();

                            SceneManager.LoadScene("IntroScene");

                        });

                    }
                });

            }
        }

        // Update is called once per frame
        void Update()
        {
            
        }
    }
}
