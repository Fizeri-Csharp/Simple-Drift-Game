using UnityEngine;
using TMPro; 

namespace MoonChsarp.UI
{
    public class FPSDisplay : MonoBehaviour
    {
        [Header("Settings")]
        public TextMeshProUGUI fpsText;
        public float updateInterval = 0.5f;

        private float _accum = 0;
        private int _frames = 0;
        private float _timeLeft;

        void Start()
        {
            if (fpsText == null)
            {
                fpsText = GetComponent<TextMeshProUGUI>();
            }
            _timeLeft = updateInterval;
        }

        void Update()
        {
            _timeLeft -= Time.unscaledDeltaTime;

            _accum += 1.0f / Time.unscaledDeltaTime;
            _frames++;

            if (_timeLeft <= 0.0f)
            {
                float fps = _accum / _frames;


                fpsText.text = string.Format("FPS {0:F0}", fps);


                if (fps < 30) fpsText.color = Color.red;
                else if (fps < 60) fpsText.color = Color.yellow;
                else fpsText.color = Color.green;


                _timeLeft = updateInterval;
                _accum = 0.0f;
                _frames = 0;
            }
        }
    }
}
