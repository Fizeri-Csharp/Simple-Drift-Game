using TMPro;
using UnityEngine;
using System;
namespace MoonChsarp.UI
{
    public class LoadingController : MonoBehaviour
    {
        public TextMeshProUGUI LoadingText;

        public static Action<string> UpdateLoadingText;

        private void OnEnable()
        {
            UpdateLoadingText += UpdateText;
        }

        private void OnDisable()
        {
            UpdateLoadingText -= UpdateText;
        }

        private void UpdateText(string text)
        {
            LoadingText.text = text + "...";    
        }
    }
}

