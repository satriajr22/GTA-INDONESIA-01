using UnityEngine;

namespace GTAIndonesia
{
    public sealed class Stage3PopulationFactory : MonoBehaviour
    {
        [SerializeField] private int pedestrianCount = 18;
        [SerializeField] private int trafficCount = 8;

        [ContextMenu("Build Stage 3 Population")]
        public void BuildPopulation()
        {
            Random.InitState(303);
            for (int i = 0; i < pedestrianCount; i++)
            {
                Vector3 position = new Vector3(Random.Range(-7f, 7f), 1f,
                    Random.Range(-65f, 65f));
                CreatePedestrian(position, i);
            }

            for (int i = 0; i < trafficCount; i++)
            {
                Vector3 position = new Vector3(i % 2 == 0 ? -3f : 3f, 0.8f,
                    -70f + i * 18f);
                CreateTrafficVehicle(position, i);
            }

            CreatePolice(new Vector3(-5f, 1f, 30f));
        }

        private static void CreatePedestrian(Vector3 position, int index)
        {
            var pedestrian = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            pedestrian.name = "NPC Pedestrian " + index;
            pedestrian.transform.position = position;
            Object.DestroyImmediate(pedestrian.GetComponent<Collider>());
            pedestrian.AddComponent<NPC.PedestrianAgent>();
        }

        private static void CreateTrafficVehicle(Vector3 position, int index)
        {
            var vehicle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            vehicle.name = "Traffic vehicle " + index;
            vehicle.transform.position = position;
            vehicle.transform.localScale = new Vector3(1.8f, 0.7f, 3.8f);
            var body = vehicle.AddComponent<Rigidbody>();
            body.mass = 1400f;
            body.centerOfMass = new Vector3(0f, -0.4f, 0f);
            vehicle.AddComponent<Traffic.VehicleTrafficAgent>();
        }

        private static void CreatePolice(Vector3 position)
        {
            var police = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            police.name = "Patrol police";
            police.transform.position = position;
            Object.DestroyImmediate(police.GetComponent<Collider>());
            police.AddComponent<NPC.PedestrianAgent>();
            police.AddComponent<NPC.PolicePatrolAgent>();
        }
    }
}
