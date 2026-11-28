using UnityEngine;

namespace GTAIndonesia
{
    public sealed class VehicleFactory : MonoBehaviour
    {
        [SerializeField] private int count = 3;

        [ContextMenu("Build 3D Vehicle Blockouts")]
        public void BuildVehicles()
        {
            for (int i = 0; i < count; i++)
                CreateVehicle(new Vector3(3.5f, 0.7f, -30f + i * 14f), i);
        }

        public static GameObject CreateVehicle(Vector3 position, int variant)
        {
            var root = new GameObject("Drivable vehicle blockout " + variant);
            root.transform.position = position;

            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Replace with detailed vehicle model";
            body.transform.SetParent(root.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.45f, 0f);
            body.transform.localScale = new Vector3(1.9f, 0.65f, 4.1f);

            var cabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cabin.name = "Replace with vehicle interior/dash";
            cabin.transform.SetParent(root.transform, false);
            cabin.transform.localPosition = new Vector3(0f, 1.05f, -0.15f);
            cabin.transform.localScale = new Vector3(1.55f, 0.55f, 1.75f);

            var rb = root.AddComponent<Rigidbody>();
            rb.mass = 1450f;
            rb.drag = 0.04f;
            rb.angularDrag = 0.5f;

            var wheelColliders = new System.Collections.Generic.List<WheelCollider>();
            var wheelVisuals = new System.Collections.Generic.List<Transform>();

            CreateWheel(root.transform, "FL", new Vector3(-0.95f, 0.25f, 1.35f), wheelColliders, wheelVisuals);
            CreateWheel(root.transform, "FR", new Vector3(0.95f, 0.25f, 1.35f), wheelColliders, wheelVisuals);
            CreateWheel(root.transform, "RL", new Vector3(-0.95f, 0.25f, -1.35f), wheelColliders, wheelVisuals);
            CreateWheel(root.transform, "RR", new Vector3(0.95f, 0.25f, -1.35f), wheelColliders, wheelVisuals);

            var controller = root.AddComponent<GTAIndonesia.Vehicles.VehicleController>();
            var visuals = wheelVisuals.ToArray();
            controller.Configure(wheelColliders.ToArray(),
                new[] { wheelColliders[0], wheelColliders[1] }, visuals);

            return root;
        }

        private static void CreateWheel(Transform root, string name, Vector3 position,
            System.Collections.Generic.List<WheelCollider> colliders,
            System.Collections.Generic.List<Transform> visuals)
        {
            var wheel = new GameObject(name);
            wheel.transform.SetParent(root, false);
            wheel.transform.localPosition = position;

            var collider = wheel.AddComponent<WheelCollider>();
            collider.radius = 0.38f;
            collider.mass = 20f;
            collider.suspensionDistance = 0.22f;
            collider.suspensionSpring = new JointSpring
            {
                spring = 35000f,
                damper = 4500f,
                targetPosition = 0.5f
            };
            colliders.Add(collider);

            var visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            visual.name = name + " visual blockout";
            visual.transform.SetParent(wheel.transform, false);
            visual.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            visual.transform.localScale = new Vector3(0.76f, 0.15f, 0.76f);
            Object.DestroyImmediate(visual.GetComponent<Collider>());
            visuals.Add(visual.transform);
        }
    }
}
