using KnightFight.Gameplay;
using UnityEngine;

namespace KnightFight.Combat
{
    public struct JoustHitData
    {
        public float RelativeSpeed;
        public float TimingQuality;
        public float AimAlignment;
        public float BasePower;
        public float FinalImpact;
        public bool DefenderUnhorsed;
    }

    /// <summary>
    /// Lightweight collision result calculator for early gameplay tuning.
    /// </summary>
    public class JoustResolver : MonoBehaviour
    {
        [Header("Impact")]
        [SerializeField] private float massFactor = 1f;
        [SerializeField] private float unhorseThreshold = 24f;

        [Header("Debug")]
        [SerializeField] private bool debugLogs = true;

        public JoustHitData ResolveHit(
            HorseController attackerHorse,
            LanceController attackerLance,
            Transform attacker,
            Transform defender,
            Vector3 defenderForward)
        {
            float relativeSpeed = Mathf.Max(0f, attackerHorse.CurrentForwardSpeed);
            float distance = Vector3.Distance(attacker.position, defender.position);
            float timingQuality = attackerLance.GetStrikeTimingQuality(distance);

            Vector3 attackDir = attackerLance.GetLanceForward().normalized;
            float aimAlignment = Mathf.Clamp01(Vector3.Dot(attackDir, -defenderForward.normalized));

            float basePower = relativeSpeed * massFactor;
            float finalImpact = basePower * timingQuality * aimAlignment;
            bool defenderUnhorsed = finalImpact >= unhorseThreshold;

            var result = new JoustHitData
            {
                RelativeSpeed = relativeSpeed,
                TimingQuality = timingQuality,
                AimAlignment = aimAlignment,
                BasePower = basePower,
                FinalImpact = finalImpact,
                DefenderUnhorsed = defenderUnhorsed
            };

            if (debugLogs)
            {
                Debug.Log($"[JoustResolver] Speed={relativeSpeed:F1} Timing={timingQuality:F2} Align={aimAlignment:F2} Impact={finalImpact:F1} Unhorsed={defenderUnhorsed}");
            }

            return result;
        }
    }
}
