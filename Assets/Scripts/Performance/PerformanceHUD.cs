using UnityEngine;

namespace GTAIndonesia.Performance
{
    /// <summary>Development-only lightweight FPS and quality overlay.</summary>
    public sealed class PerformanceHUD : MonoBehaviour
    {
        [SerializeField] private bool visible = true;
        [SerializeField, Min(0.1f)] private float refreshInterval = 0.5f;
        private float nextRefresh;
        private float fps;
        private GUIStyle style;

        private void Update()
        {
            if (!visible || Time.unscaledTime < nextRefresh) return;
            nextRefresh = Time.unscaledTime + refreshInterval;
            fps = 1f / Mathf.Max(0.0001f, Time.unscaledDeltaTime);
        }

        private void OnGUI()
        {
            if (!visible) return;
            if (style == null) style = new GUIStyle(GUI.skin.label) { fontSize = 14, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
            int quality = QualitySettings.GetQualityLevel();
            string qualityName = quality >= 0 && quality < QualitySettings.names.Length ? QualitySettings.names[quality] : "Unknown";
            GUI.color = new Color(0f, 0f, 0f, 0.65f);
            GUI.Box(new Rect(16f, Screen.height - 44f, 230f, 28f), GUIContent.none);
            GUI.color = Color.white;
            GUI.Label(new Rect(24f, Screen.height - 42f, 220f, 24f), "FPS " + Mathf.RoundToInt(fps) + "  |  " + qualityName, style);
        }
    }
}
