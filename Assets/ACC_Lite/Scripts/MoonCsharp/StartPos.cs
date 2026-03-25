using UnityEngine;
namespace MoonChsarp.Game.Utility
{
    public class StartPos : MonoBehaviour
    {
        public Transform StartPositionTransform { get; private set; }

        private void Awake()
        {
            StartPositionTransform = transform;
        }

    }
}

