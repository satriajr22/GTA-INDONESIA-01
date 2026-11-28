using UnityEngine;

namespace GTAIndonesia.UI
{
    /// <summary>Compact prototype HUD: compass, player stats, wanted level and schematic nearby-entity radar.</summary>
    [DisallowMultipleComponent]
    public sealed class Stage12HUD : MonoBehaviour
    {
        [Header("Radar")]
        [SerializeField, Min(10f)] private float radarRange = 80f;
        [SerializeField, Min(80f)] private float radarSize = 170f;
        [SerializeField, Min(0.1f)] private float refreshInterval = 0.5f;
        [SerializeField] private bool rotateRadarWithPlayer = true;
        [Header("Display")]
        [SerializeField] private bool showHealth = true;
        [SerializeField] private bool showMoney = true;
        [SerializeField] private bool showWanted = true;
        [SerializeField] private bool showMission = true;

        private Transform player;
        private Combat.HealthComponent health;
        private Missions.MissionSystem missions;
        private Transform[] poi;
        private readonly System.Collections.Generic.List<Transform> radarTargets = new System.Collections.Generic.List<Transform>();
        private float nextRefresh;
        private GUIStyle labelStyle, headingStyle;

        private void Update()
        {
            if (player == null)
            {
                var found = FindObjectOfType<PlayerController>();
                if (found != null) { player = found.transform; health = found.GetComponentInChildren<Combat.HealthComponent>(); }
            }
            if (missions == null) missions = FindObjectOfType<Missions.MissionSystem>();
            if (Time.time >= nextRefresh) RefreshRadarTargets();
        }

        private void RefreshRadarTargets()
        {
            nextRefresh = Time.time + Mathf.Max(0.1f, refreshInterval);
            radarTargets.Clear();
            var traffic = FindObjectsOfType<Traffic.TrafficRouteAgent>();
            foreach (var item in traffic) if (item != null) radarTargets.Add(item.transform);
            var police = FindObjectsOfType<Police.PolicePursuitAgent>();
            foreach (var item in police) if (item != null) radarTargets.Add(item.transform);
            var services = FindObjectsOfType<World.WorldServicePoint>();
            foreach (var item in services) if (item != null) radarTargets.Add(item.transform);
        }

        private void OnGUI()
        {
            EnsureStyles();
            DrawPlayerPanel();
            DrawCompass();
            DrawRadar();
        }

        private void DrawPlayerPanel()
        {
            const float x = 16f;
            float y = 16f;
            GUI.color = new Color(0f, 0f, 0f, 0.68f);
            GUI.Box(new Rect(x, y, 250f, 124f), GUIContent.none);
            GUI.color = Color.white;
            GUI.Label(new Rect(x + 12f, y + 8f, 220f, 24f), "JAKARTA  |  STAGE 12", headingStyle);
            y += 34f;

            if (showHealth)
            {
                float value = health != null ? health.Health / Mathf.Max(1f, health.MaxHealth) : 1f;
                GUI.Label(new Rect(x + 12f, y, 58f, 20f), "HP", labelStyle);
                GUI.color = new Color(0f, 0f, 0f, 0.75f);
                GUI.Box(new Rect(x + 52f, y + 3f, 178f, 14f), GUIContent.none);
                GUI.color = value > 0.35f ? new Color(0.2f, 0.85f, 0.35f) : new Color(0.95f, 0.25f, 0.15f);
                GUI.Box(new Rect(x + 54f, y + 5f, 174f * Mathf.Clamp01(value), 10f), GUIContent.none);
                GUI.color = Color.white;
                y += 23f;
            }
            if (showMoney)
            {
                int money = Economy.EconomySystem.Instance != null ? Economy.EconomySystem.Instance.Money : 0;
                GUI.Label(new Rect(x + 12f, y, 220f, 22f), "Uang: Rp " + money.ToString("N0"), labelStyle);
                y += 22f;
            }
            if (showWanted)
            {
                int wanted = Police.WantedSystem.Instance != null ? Police.WantedSystem.Instance.WantedLevel : 0;
                GUI.color = new Color(1f, 0.77f, 0.12f);
                GUI.Label(new Rect(x + 12f, y, 220f, 22f), "Wanted: " + new string('\u2605', wanted) + new string('\u2606', 5 - wanted), labelStyle);
                GUI.color = Color.white;
            }

            if (showMission && missions != null && missions.ActiveMission != null)
            {
                var mission = missions.ActiveMission;
                GUI.color = new Color(0f, 0f, 0f, 0.68f);
                GUI.Box(new Rect(x, 148f, 250f, 58f), GUIContent.none);
                GUI.color = Color.white;
                GUI.Label(new Rect(x + 12f, 152f, 226f, 22f), mission.title, headingStyle);
                GUI.Label(new Rect(x + 12f, 176f, 226f, 26f), mission.description, labelStyle);
            }
        }

        private void DrawCompass()
        {
            float heading = player != null ? player.eulerAngles.y : (Camera.main != null ? Camera.main.transform.eulerAngles.y : 0f);
            string cardinal = Cardinal(heading);
            float width = 270f;
            GUI.color = new Color(0f, 0f, 0f, 0.68f);
            GUI.Box(new Rect(Screen.width * 0.5f - width * 0.5f, 16f, width, 38f), GUIContent.none);
            GUI.color = Color.white;
            GUI.Label(new Rect(Screen.width * 0.5f - width * 0.5f, 21f, width, 28f), cardinal + "  |  " + Mathf.RoundToInt(heading) + "°", headingStyle);
        }

        private void DrawRadar()
        {
            float size = radarSize;
            Rect bounds = new Rect(Screen.width - size - 18f, 18f, size, size);
            GUI.color = new Color(0f, 0f, 0f, 0.72f);
            GUI.Box(bounds, GUIContent.none);
            GUI.color = new Color(1f, 1f, 1f, 0.8f);
            GUI.Label(new Rect(bounds.x, bounds.y + 4f, size, 22f), "RADAR  " + Mathf.RoundToInt(radarRange) + "m", headingStyle);

            float cx = bounds.center.x, cy = bounds.center.y + 9f;
            GUI.color = new Color(0.3f, 0.75f, 0.65f, 0.55f);
            GUI.Box(new Rect(cx - size * 0.38f, cy - size * 0.38f, size * 0.76f, size * 0.76f), GUIContent.none);
            GUI.color = new Color(0.5f, 0.85f, 0.8f, 0.45f);
            GUI.Box(new Rect(cx - 0.5f, cy - size * 0.38f, 1f, size * 0.76f), GUIContent.none);
            GUI.Box(new Rect(cx - size * 0.38f, cy - 0.5f, size * 0.76f, 1f), GUIContent.none);

            if (player != null)
            {
                GUI.color = Color.green;
                GUI.Box(new Rect(cx - 5f, cy - 5f, 10f, 10f), GUIContent.none);
                float yaw = rotateRadarWithPlayer ? -player.eulerAngles.y : 0f;
                foreach (var target in radarTargets)
                {
                    if (target == null) continue;
                    Vector3 delta = target.position - player.position;
                    float distance = new Vector2(delta.x, delta.z).magnitude;
                    if (distance > radarRange) continue;
                    Vector2 local = new Vector2(delta.x, delta.z);
                    local = rotateRadarWithPlayer ? Rotate(local, yaw) : local;
                    float scale = size * 0.76f / (2f * radarRange);
                    float px = cx + local.x * scale;
                    float py = cy - local.y * scale;
                    bool isPolice = target.GetComponent<Police.PolicePursuitAgent>() != null;
                    bool isService = target.GetComponent<World.WorldServicePoint>() != null;
                    GUI.color = isPolice ? Color.red : isService ? Color.cyan : Color.yellow;
                    GUI.Box(new Rect(px - 3f, py - 3f, 6f, 6f), GUIContent.none);
                }
                var mission = missions != null ? missions.ActiveMission : null;
                if (mission != null && !missions.IsCompleted)
                {
                    Vector3 delta = mission.objectivePosition - player.position;
                    Vector2 local = new Vector2(delta.x, delta.z);
                    if (rotateRadarWithPlayer) local = Rotate(local, -player.eulerAngles.y);
                    float scale = size * 0.76f / (2f * radarRange);
                    GUI.color = Color.magenta;
                    GUI.Box(new Rect(cx + local.x * scale - 4f, cy - local.y * scale - 4f, 8f, 8f), GUIContent.none);
                }
            }
            GUI.color = Color.white;
        }

        private void EnsureStyles()
        {
            if (labelStyle != null) return;
            labelStyle = new GUIStyle(GUI.skin.label) { fontSize = 14, normal = { textColor = Color.white } };
            headingStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };
        }

        private static Vector2 Rotate(Vector2 value, float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            float sin = Mathf.Sin(radians), cos = Mathf.Cos(radians);
            return new Vector2(value.x * cos - value.y * sin, value.x * sin + value.y * cos);
        }

        private static string Cardinal(float heading)
        {
            string[] directions = { "N", "NE", "E", "SE", "S", "SW", "W", "NW" };
            int index = Mathf.RoundToInt(Mathf.Repeat(heading, 360f) / 45f) % directions.Length;
            return directions[index];
        }
    }
}
