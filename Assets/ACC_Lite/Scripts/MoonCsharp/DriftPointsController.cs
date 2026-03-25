using UnityEngine;
using TMPro;
using Fizeri.Drift.UI;

namespace Fizeri.Car.Drift
{
    public class DriftPointsController : MonoBehaviour
    {
        [Header("Settings")]
        private Rigidbody rigitBody;
        private float minAngle = 10f;
        private float minSpeed = 5f;
        private float pointsMultiplier = 2f;

        private float totalScore = 0f;
        private float currentDriftScore = 0f;
        private bool isDrifting = false;

        private DriftUI UI;

        private void Start()
        {
            rigitBody = GameObject.FindAnyObjectByType<CarController>().GetComponent<Rigidbody>();
            if(rigitBody != null)
            {
                Debug.Log("RigitBody is Inited!");
            }
            UI = FindAnyObjectByType<DriftUI>();
        }

        void Update()
        {
            CalculateDrift();
            UpdateUI();
        }

        void CalculateDrift()
        {
           
            float speed = rigitBody.velocity.magnitude;

           
            float driftAngle = Vector3.Angle(transform.forward, rigitBody.velocity);

           
            if (speed > minSpeed && driftAngle > minAngle && driftAngle < 90f)
            {
                isDrifting = true;

                // Начисляем очки: угол * скорость * коэффициент
                float addedPoints = driftAngle * speed * pointsMultiplier * Time.deltaTime;
                if(addedPoints >= 300)
                {
                    pointsMultiplier += 3;
                }
                currentDriftScore += addedPoints;
            }
            else
            {
                if (isDrifting)
                {
                    StopDrift();
                }
            }
        }

        void StopDrift()
        {
            isDrifting = false;
            totalScore += currentDriftScore;
            currentDriftScore = 0;
            
        }

        void UpdateUI()
        {
            if (UI != null)
            {
                UI.OnUpdateUI?.Invoke(currentDriftScore, totalScore, isDrifting);
            }
            else
            {
                UI = FindAnyObjectByType<DriftUI>();
            }
            
        }

       
        public void Crash()
        {
            currentDriftScore = 0;
            isDrifting = false;
        }
    }
}
