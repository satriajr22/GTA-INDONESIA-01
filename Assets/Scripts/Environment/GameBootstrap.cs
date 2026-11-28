using UnityEngine;

namespace GTAIndonesia
{
    /// <summary>Creates a playable, dependency-free Stage 1 test district at runtime.</summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private bool buildOnStart = true;
        [SerializeField] private int citySeed = 1401;

        private void Start()
        {
            if (buildOnStart) BuildPrototype();
        }

        [ContextMenu("Build Stage 1 Prototype")]
        public void BuildPrototype()
        {
            if (FindObjectOfType<PlayerController>() != null) return;
            Random.InitState(citySeed);
            BuildDistrict();
            var player = new GameObject("Player (temporary capsule visual)");
            player.transform.position = new Vector3(0f, 1.1f, -5f);
            var controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.35f;
            controller.center = new Vector3(0f, 0f, 0f);
            var visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.name = "Replace with rigged human character asset";
            visual.transform.SetParent(player.transform, false);
            visual.transform.localPosition = Vector3.zero;
            Destroy(visual.GetComponent<Collider>());
            player.AddComponent<PlayerController>();

            var cameraObject = new GameObject("Third Person Camera");
            var camera = cameraObject.AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.fieldOfView = 65f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 350f;
            cameraObject.AddComponent<AudioListener>();
            var orbit = cameraObject.AddComponent<ThirdPersonCamera>();
            orbit.SetTarget(player.transform);
            gameObject.AddComponent<MobileControls>();
            RenderSettings.ambientLight = new Color(0.55f, 0.57f, 0.6f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.62f, 0.68f, 0.72f);
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 70f;
            RenderSettings.fogEndDistance = 250f;
        }

        private static void BuildDistrict()
        {
            MakeCube("Ground", new Vector3(0f, -0.3f, 0f), new Vector3(180f, 0.5f, 180f), new Color(0.27f, 0.34f, 0.25f));
            MakeCube("Jakarta test road", new Vector3(0f, -0.02f, 0f), new Vector3(12f, 0.08f, 150f), new Color(0.12f, 0.13f, 0.14f));
            MakeCube("Cross street", new Vector3(0f, 0.0f, 18f), new Vector3(150f, 0.08f, 10f), new Color(0.12f, 0.13f, 0.14f));
            for (int z = -60; z <= 60; z += 12)
            {
                MakeCube("Road marking", new Vector3(0f, 0.05f, z), new Vector3(0.18f, 0.02f, 5f), new Color(0.95f, 0.82f, 0.2f));
                MakeCube("Sidewalk", new Vector3(-8f, 0.16f, z), new Vector3(3.2f, 0.3f, 11f), new Color(0.48f, 0.47f, 0.43f));
                MakeCube("Sidewalk", new Vector3(8f, 0.16f, z), new Vector3(3.2f, 0.3f, 11f), new Color(0.48f, 0.47f, 0.43f));
            }
            for (int side = -1; side <= 1; side += 2)
            for (int z = -65; z <= 65; z += 18)
            {
                float height = Random.Range(9f, 32f);
                float x = side * Random.Range(17f, 32f);
                var building = MakeCube("District building (blockout)", new Vector3(x, height / 2f, z),
                    new Vector3(Random.Range(9f, 17f), height, Random.Range(10f, 16f)),
                    new Color(Random.Range(0.35f, 0.68f), Random.Range(0.38f, 0.68f), Random.Range(0.4f, 0.72f)));
                building.isStatic = true;
            }
            var sunObject = new GameObject("Daylight");
            var sun = sunObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.1f;
            sunObject.transform.rotation = Quaternion.Euler(48f, -28f, 0f);
        }

        private static GameObject MakeCube(string name, Vector3 position, Vector3 scale, Color color)
        {
            var item = GameObject.CreatePrimitive(PrimitiveType.Cube);
            item.name = name;
            item.transform.position = position;
            item.transform.localScale = scale;
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            material.color = color;
            item.GetComponent<Renderer>().sharedMaterial = material;
            return item;
        }
    }
}
