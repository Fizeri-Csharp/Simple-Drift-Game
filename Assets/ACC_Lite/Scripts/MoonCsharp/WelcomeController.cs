using UnityEngine;
using UnityEngine.SceneManagement;

namespace MoonChsarp.Manager.Welcome
{
    public class WelcomeController : MonoBehaviour
    {
        public void Play()
        {
            SceneManager.LoadScene("Game");
        }
    }
}

