using Michsky.MUIP;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
namespace MoonChsarp.Game
{
    public class PauseMenu : MonoBehaviour
    {
        public GameObject Panel;

        public KeyCode PauseKeyCode;

        public ButtonManager PauseButton;


        private void Awake()
        {
            PauseButton.onClick.AddListener(()=> { PausePanel(true); });
            PauseButton.UpdateUI();
        }


        protected void PausePanel(bool value)
        {
            Panel.SetActive(value);
        }

        private void Update()
        {
            if (Input.GetKeyDown(PauseKeyCode))
            {
                PausePanel(!Panel.activeSelf);
            }
        }

        public void ExitInMenu()
        {
            SceneManager.LoadScene("Welcome");
        }

        public void ClosePausePanel()
        {
            PausePanel(false);
        }
    }
}

