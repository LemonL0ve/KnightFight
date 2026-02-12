using UnityEngine;

namespace KnightFight.Gameplay
{
    /// <summary>
    /// Rotates lance in a limited pitch/yaw window and exposes strike timing quality.
    /// </summary>
    public class LanceController : MonoBehaviour
    {
        [SerializeField] private Transform lancePivot;

        [Header("Aim")]
        [SerializeField] private float yawLimit = 20f;
        [SerializeField] private float pitchLimit = 15f;
        [SerializeField] private float aimSpeed = 60f;

        [Header("Timing")]
        [SerializeField] private float idealStrikeDistance = 2.25f;
        [SerializeField] private float strikeTolerance = 0.6f;

        private float _yaw;
        private float _pitch;

        private void Awake()
        {
            if (lancePivot == null)
            {
                lancePivot = transform;
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            float horizontal = Input.GetAxisRaw("Mouse X");
            float vertical = -Input.GetAxisRaw("Mouse Y");

            _yaw = Mathf.Clamp(_yaw + horizontal * aimSpeed * dt, -yawLimit, yawLimit);
            _pitch = Mathf.Clamp(_pitch + vertical * aimSpeed * dt, -pitchLimit, pitchLimit);

            lancePivot.localRotation = Quaternion.Euler(_pitch, _yaw, 0f);
        }

        public float GetStrikeTimingQuality(float currentDistance)
        {
            float delta = Mathf.Abs(currentDistance - idealStrikeDistance);
            if (delta > strikeTolerance)
            {
                return 0f;
            }

            return 1f - (delta / strikeTolerance);
        }

        public Vector3 GetLanceForward() => lancePivot.forward;
    }
}
