using UnityEngine;

namespace KnightFight.Gameplay
{
    /// <summary>
    /// Simple lane-based horse movement for a joust run.
    /// Forward speed auto-accelerates while player controls lateral positioning.
    /// </summary>
    public class HorseController : MonoBehaviour
    {
        [Header("Forward Motion")]
        [SerializeField] private float maxForwardSpeed = 18f;
        [SerializeField] private float acceleration = 20f;

        [Header("Lane Control")]
        [SerializeField] private float lateralSpeed = 7f;
        [SerializeField] private float laneHalfWidth = 2.5f;

        [Header("State")]
        [SerializeField] private bool autoRun = true;

        public float CurrentForwardSpeed { get; private set; }

        private float _currentLateral;

        private void Update()
        {
            float dt = Time.deltaTime;

            if (autoRun)
            {
                CurrentForwardSpeed = Mathf.MoveTowards(CurrentForwardSpeed, maxForwardSpeed, acceleration * dt);
            }
            else
            {
                CurrentForwardSpeed = Mathf.MoveTowards(CurrentForwardSpeed, 0f, acceleration * dt);
            }

            float lateralInput = Input.GetAxisRaw("Horizontal");
            _currentLateral += lateralInput * lateralSpeed * dt;
            _currentLateral = Mathf.Clamp(_currentLateral, -laneHalfWidth, laneHalfWidth);

            Vector3 pos = transform.position;
            pos.x = _currentLateral;
            pos.z += CurrentForwardSpeed * dt;
            transform.position = pos;
        }

        public void StopRun() => autoRun = false;
        public void StartRun() => autoRun = true;
    }
}
