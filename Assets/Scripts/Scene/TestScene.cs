/*
 * Class: TestScene
 * Author: Yuchan Bae
 * Created: 2024년 5월 31일 금요일
 * Description: (Write DESCRIPTION)
 */

using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Scene
{
    public class TestScene : MonoBehaviour
    {
        private void Start()
        {
            Managers.PreLoad((() => SceneManager.LoadScene("PlayScene")));
        }
    }
}