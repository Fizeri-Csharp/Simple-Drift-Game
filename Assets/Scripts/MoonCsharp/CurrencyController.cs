using UnityEngine;
using TMPro;
using System;
namespace MoonChsarp.Main
{
    public class CurrencyController : MonoBehaviour
    {
        public TextMeshProUGUI ScoreText;


        public static Action UpdateUI { get; private set; }


        private void Start()
        {
            UpdateInterface();
        }

        private void UpdateInterface()
        {
            ScoreText.text = "Max Score: " + PlayerPrefs.GetFloat("MaxScore", 0).ToString();
        }

        private void OnEnable()
        {
            UpdateUI += UpdateInterface;
        }

        private void OnDisable()
        {
            UpdateUI -= UpdateInterface;
        }

        public static void SetMaxScore(float score)
        {
            float currentmaxScore = PlayerPrefs.GetFloat("MaxScore", 0f);
            if (score > currentmaxScore)
            {
                PlayerPrefs.SetFloat("MaxScore", score);
            }
        }

        public static float GetMaxScore()
        {
            return PlayerPrefs.GetFloat("MaxScore", 0);
        }

    }
}

