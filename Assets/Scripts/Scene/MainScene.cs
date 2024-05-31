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
                Managers.PreLoad((() =>
                {
                    _loaded = true;
                    SceneManager.LoadScene("IntroScene");
                }));
            }
        }

        // Update is called once per frame
        void Update()
        {
            
        }
    }
}
