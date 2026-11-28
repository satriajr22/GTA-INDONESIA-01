using System.Collections.Generic;
using UnityEngine;

namespace GTAIndonesia.Traffic
{
    /// <summary>Creates a bounded set of lightweight ambient cars on configured waypoint routes.</summary>
    public sealed class TrafficDirector : MonoBehaviour
    {
        [SerializeField] private TrafficRoute[] routes;
        [SerializeField, Range(0, 40)] private int vehicleCount = 8;
        [SerializeField] private Vector2 speedRange = new Vector2(6f, 10f);
        [SerializeField] private Vector3 vehicleScale = new Vector3(1.8f, 0.8f, 3.8f);
        [SerializeField] private int randomSeed = 1101;
        [SerializeField] private bool spawnOnStart = true;
        private readonly List<GameObject> spawned = new List<GameObject>();

        private void Start()
        {
            if (spawnOnStart) SpawnTraffic();
        }

        [ContextMenu("Spawn Ambient Traffic")]
        public void SpawnTraffic()
        {
            ClearTraffic();
            if (routes == null || routes.Length == 0 || vehicleCount <= 0) return;
            Random.State oldState = Random.state;
            Random.InitState(randomSeed);
            var usable = new List<TrafficRoute>();
            foreach (var route in routes) if (route != null && route.Count > 0) usable.Add(route);
            for (int i = 0; i < vehicleCount && usable.Count > 0; i++)
            {
                TrafficRoute route = usable[Random.Range(0, usable.Count)];
                int waypointIndex = Random.Range(0, route.Count);
                Transform point = route.GetWaypoint(waypointIndex);
                if (point == null) continue;
                var car = GameObject.CreatePrimitive(PrimitiveType.Cube);
                car.name = "Ambient traffic " + (i + 1);
                car.transform.SetPositionAndRotation(point.position + Vector3.up * (vehicleScale.y * 0.5f), point.rotation);
                car.transform.localScale = vehicleScale;
                car.transform.SetParent(transform, true);
                var body = car.AddComponent<Rigidbody>();
                body.mass = 1200f;
                body.drag = 0.05f;
                body.angularDrag = 1.5f;
                body.centerOfMass = new Vector3(0f, -0.35f, 0f);
                var agent = car.AddComponent<TrafficRouteAgent>();
                agent.Configure(route, waypointIndex, Random.Range(Mathf.Min(speedRange.x, speedRange.y), Mathf.Max(speedRange.x, speedRange.y)));
                spawned.Add(car);
            }
            Random.state = oldState;
        }

        public void ClearTraffic()
        {
            for (int i = spawned.Count - 1; i >= 0; i--)
                if (spawned[i] != null) Destroy(spawned[i]);
            spawned.Clear();
        }

        private void OnDestroy() { ClearTraffic(); }
    }
}
