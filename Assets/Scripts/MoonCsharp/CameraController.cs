using UnityEngine;
using UnityEngine.EventSystems;
namespace Fizeri.Car
{
    public class CameraController : MonoBehaviour
    {
        [Header("Target")]
        public Transform target;

        [Header("Distance Settings")]
        public float distance = 6.15f;
        public float height = 4.15f;
        public float lookAtHeight = 1.0f;

        [Header("Smoothing")]
        public float rotationDamping = 3.0f;
        public float heightDamping = 2.0f;
        public float positionDamping = 5.0f;

        [Header("Control Settings")]
        public float mouseSensitivity = 3.0f;
        public float touchSensitivity = 0.2f; 
        public float returnDelay = 2.0f;
        public float minYAngle = -10f;
        public float maxYAngle = 60f;

        private float mouseX = 0f;
        private float mouseY = 0f;
        private float lastInputTime;

        void Start()
        {
            if (target) mouseX = target.eulerAngles.y;
        }

        private void LateUpdate()
        {
            if (!target) return;

            bool isInputActive = false;
            float deltaX = 0;
            float deltaY = 0;

           
            if (Input.GetMouseButton(0) && !IsPointerOverUI())
            {
                deltaX = Input.GetAxis("Mouse X") * mouseSensitivity;
                deltaY = Input.GetAxis("Mouse Y") * mouseSensitivity;
                isInputActive = true;
            }

            
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);

                
                if (!IsPointerOverUI(touch.fingerId))
                {
                    if (touch.phase == TouchPhase.Moved)
                    {
                        deltaX = touch.deltaPosition.x * touchSensitivity;
                        deltaY = touch.deltaPosition.y * touchSensitivity;
                        isInputActive = true;
                    }
                }
            }

            
            if (isInputActive)
            {
                mouseX += deltaX;
                mouseY -= deltaY;
                mouseY = Mathf.Clamp(mouseY, minYAngle, maxYAngle);
                lastInputTime = Time.time;
            }

            // Логика возврата за спину
            float targetRotationAngle = target.eulerAngles.y;
            if (Time.time - lastInputTime > returnDelay)
            {
                mouseX = Mathf.LerpAngle(mouseX, targetRotationAngle, rotationDamping * Time.deltaTime);
                mouseY = Mathf.Lerp(mouseY, 0, rotationDamping * Time.deltaTime);
            }

            
            Quaternion rotation = Quaternion.Euler(mouseY, mouseX, 0);
            float wantedHeight = target.position.y + height;
            float currentHeight = Mathf.Lerp(transform.position.y, wantedHeight, heightDamping * Time.deltaTime);

            Vector3 targetPosition = target.position - (rotation * Vector3.forward * distance);
            targetPosition.y = currentHeight;

            transform.position = Vector3.Lerp(transform.position, targetPosition, positionDamping * Time.deltaTime);

            Vector3 lookPoint = target.position + Vector3.up * lookAtHeight;
            transform.LookAt(lookPoint);
        }

        
        private bool IsPointerOverUI(int fingerId = -1)
        {
            if (EventSystem.current == null) return false;

            if (fingerId == -1)
                return EventSystem.current.IsPointerOverGameObject();
            else
                return EventSystem.current.IsPointerOverGameObject(fingerId);
        }
    }
}

