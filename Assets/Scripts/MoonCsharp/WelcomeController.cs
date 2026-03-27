using UnityEngine;
using UnityEngine.SceneManagement;

namespace MoonChsarp.Manager.Welcome
{
    public class WelcomeController : MonoBehaviour
    {
        public static void Play()
        {
            SceneManager.LoadScene("Game");
        }
    }
}

