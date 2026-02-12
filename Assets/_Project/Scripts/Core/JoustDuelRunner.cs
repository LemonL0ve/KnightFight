using KnightFight.Combat;
using KnightFight.Gameplay;
using UnityEngine;

namespace KnightFight.Core
{
    /// <summary>
    /// Runs a single debug joust and logs impact once riders are close.
    /// </summary>
    public class JoustDuelRunner : MonoBehaviour
    {
        [SerializeField] private float hitDistance = 2.8f;

        private JoustResolver _resolver;
        private Transform _attacker;
        private HorseController _attackerHorse;
        private LanceController _attackerLance;
        private Transform _defender;
        private bool _resolved;

        public void Initialize(
            JoustResolver resolver,
            Transform attacker,
            HorseController attackerHorse,
            LanceController attackerLance,
            Transform defender)
        {
            _resolver = resolver;
            _attacker = attacker;
            _attackerHorse = attackerHorse;
            _attackerLance = attackerLance;
            _defender = defender;
        }

        private void Update()
        {
            if (_resolved || _resolver == null)
            {
                return;
            }

            if (Vector3.Distance(_attacker.position, _defender.position) <= hitDistance)
            {
                JoustHitData result = _resolver.ResolveHit(
                    _attackerHorse,
                    _attackerLance,
                    _attacker,
                    _defender,
                    _defender.forward);

                _resolved = true;

                if (result.DefenderUnhorsed)
                {
                    _defender.position += Vector3.right * 3f;
                }
            }
        }
    }
}
