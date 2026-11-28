using UnityEngine;

namespace GTAIndonesia.UI
{
    /// <summary>Keyboard-accessible prototype settings panel. Press Escape to open or close.</summary>
    public sealed class SettingsMenu : MonoBehaviour
    {
        [SerializeField] private KeyCode toggleKey = KeyCode.Escape;
        [SerializeField] private bool startOpen;
        private bool isOpen;
        private GameSettingsManager settings;
        private GUIStyle titleStyle;

        private void Awake()
        {
            settings = GameSettingsManager.Instance;
            if (settings == null) settings = FindObjectOfType<GameSettingsManager>();
            isOpen = startOpen;
        }

        private void Update()
        {
            if (Input.GetKeyDown(toggleKey)) isOpen = !isOpen;
            if (settings == null) settings = GameSettingsManager.Instance != null ? GameSettingsManager.Instance : FindObjectOfType<GameSettingsManager>();
        }

        private void OnGUI()
        {
            if (!isOpen || settings == null) return;
            if (titleStyle == null) titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 21, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            float width = 380f, height = 330f;
            Rect panel = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
            GUI.color = new Color(0.06f, 0.08f, 0.1f, 0.96f);
            GUI.Box(panel, GUIContent.none);
            GUI.color = Color.white;
            GUILayout.BeginArea(new Rect(panel.x + 24f, panel.y + 16f, width - 48f, height - 32f));
            GUILayout.Label("PENGATURAN", titleStyle, GUILayout.Height(38f));

            GUILayout.Space(10f);
            GUILayout.Label("Volume utama: " + Mathf.RoundToInt(settings.MasterVolume * 100f) + "%");
            float volume = GUILayout.HorizontalSlider(settings.MasterVolume, 0f, 1f);
            if (!Mathf.Approximately(volume, settings.MasterVolume)) settings.SetMasterVolume(volume);

            GUILayout.Space(10f);
            GUILayout.Label("Sensitivitas kamera: " + settings.LookSensitivity.ToString("0.00"));
            float sensitivity = GUILayout.HorizontalSlider(settings.LookSensitivity, 0.03f, 0.5f);
            if (!Mathf.Approximately(sensitivity, settings.LookSensitivity)) settings.SetLookSensitivity(sensitivity);

            GUILayout.Space(12f);
            GUILayout.Label("Kualitas grafis: " + CurrentQualityName());
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("−", GUILayout.Height(32f))) settings.SetQualityLevel(QualitySettings.GetQualityLevel() - 1);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("+", GUILayout.Height(32f))) settings.SetQualityLevel(QualitySettings.GetQualityLevel() + 1);
            GUILayout.EndHorizontal();

            GUILayout.Space(8f);
            GUILayout.Label("Target FPS: " + settings.TargetFrameRate);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("30", GUILayout.Height(30f))) settings.SetTargetFrameRate(30);
            if (GUILayout.Button("60", GUILayout.Height(30f))) settings.SetTargetFrameRate(60);
            if (GUILayout.Button("90", GUILayout.Height(30f))) settings.SetTargetFrameRate(90);
            if (GUILayout.Button("120", GUILayout.Height(30f))) settings.SetTargetFrameRate(120);
            GUILayout.EndHorizontal();

            GUILayout.Space(10f);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Simpan", GUILayout.Height(34f))) settings.Save();
            if (GUILayout.Button("Default", GUILayout.Height(34f))) settings.ResetDefaults();
            if (GUILayout.Button("Tutup", GUILayout.Height(34f))) isOpen = false;
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }

        private static string CurrentQualityName()
        {
            var names = QualitySettings.names;
            int level = QualitySettings.GetQualityLevel();
            return names != null && level >= 0 && level < names.Length ? names[level] : "Default";
        }
    }
}
