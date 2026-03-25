using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Fizeri.Drift.UI
{
    public class DriftUI : MonoBehaviour
    {
        public TextMeshProUGUI CurrentScore;
        public TextMeshProUGUI Totalscore;

        public Action<float, float, bool> OnUpdateUI { get; set; }

        private void Awake()
        {
            OnUpdateUI += UpdateUI;
        }

        public void UpdateUI(float CurrentScoreValue, float TotalScoreValue, bool isdrifting)
        {
            CurrentScore.text = isdrifting ? "+" + Mathf.FloorToInt(CurrentScoreValue).ToString() : "";
            Totalscore.text = "Total: " + Mathf.FloorToInt(TotalScoreValue).ToString();
            if (CurrentScoreValue >= 30000)
            {
                CurrentScore.color = Color.red;
            }
            else
            {
                CurrentScore.color = Color.white;
            }
        }

        private void OnDestroy()
        {
            OnUpdateUI -= UpdateUI;
        }
    }
}

