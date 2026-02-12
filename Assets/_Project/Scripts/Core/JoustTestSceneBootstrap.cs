using KnightFight.Combat;
using KnightFight.Gameplay;
using UnityEngine;

namespace KnightFight.Core
{
    /// <summary>
    /// Drop this on an empty scene to spawn a playable placeholder joust setup:
    /// arena ground + two capsule riders + resolver wiring.
    /// </summary>
    public class JoustTestSceneBootstrap : MonoBehaviour
    {
        [SerializeField] private float laneOffset = 1.5f;
        [SerializeField] private float spawnDistance = 20f;

        private void Start()
        {
            CreateGround();

            GameObject player = CreateRider("PlayerRider", new Vector3(-laneOffset, 1f, -spawnDistance), Quaternion.identity, true);
            GameObject enemy = CreateRider("EnemyRider", new Vector3(laneOffset, 1f, spawnDistance), Quaternion.Euler(0f, 180f, 0f), false);

            var resolver = gameObject.AddComponent<JoustResolver>();
            var duel = gameObject.AddComponent<JoustDuelRunner>();
            duel.Initialize(
                resolver,
                player.transform,
                player.GetComponent<HorseController>(),
                player.GetComponent<LanceController>(),
                enemy.transform);
        }

        private static void CreateGround()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "JoustGround";
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = new Vector3(2f, 1f, 6f);
        }

        private static GameObject CreateRider(string name, Vector3 position, Quaternion rotation, bool withInput)
        {
            GameObject rider = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            rider.name = name;
            rider.transform.position = position;
            rider.transform.rotation = rotation;
            rider.transform.localScale = new Vector3(1f, 2f, 1f);

            var horse = rider.AddComponent<HorseController>();
            var lanceObject = new GameObject("LancePivot");
            lanceObject.transform.SetParent(rider.transform);
            lanceObject.transform.localPosition = new Vector3(0.2f, 0.5f, 0.8f);
            lanceObject.transform.localRotation = Quaternion.identity;

            var lanceVisual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            lanceVisual.name = "LanceVisual";
            lanceVisual.transform.SetParent(lanceObject.transform);
            lanceVisual.transform.localScale = new Vector3(0.06f, 1.5f, 0.06f);
            lanceVisual.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            lanceVisual.transform.localPosition = new Vector3(0f, 0f, 1.5f);

            var lance = rider.AddComponent<LanceController>();

            if (!withInput)
            {
                horse.enabled = false;
                lance.enabled = false;
            }

            return rider;
        }
    }
}
