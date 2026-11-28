using UnityEngine;

namespace GTAIndonesia
{
    /// <summary>Applies and persists local gameplay, audio, camera and graphics preferences.</summary>
    [DisallowMultipleComponent]
    public sealed class GameSettingsManager : MonoBehaviour
    {
        public static GameSettingsManager Instance { get; private set; }
        private const string VolumeKey = "GTAIndonesia.Settings.MasterVolume";
        private const string SensitivityKey = "GTAIndonesia.Settings.LookSensitivity";
        private const string QualityKey = "GTAIndonesia.Settings.Quality";
        private const string FrameRateKey = "GTAIndonesia.Settings.FrameRate";

        [SerializeField, Range(0f, 1f)] private float masterVolume = 1f;
        [SerializeField, Range(0.03f, 0.5f)] private float lookSensitivity = 0.12f;
        [SerializeField, Min(30)] private int targetFrameRate = 60;
        public float MasterVolume => masterVolume;
        public float LookSensitivity => lookSensitivity;
        public int TargetFrameRate => targetFrameRate;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            masterVolume = PlayerPrefs.GetFloat(VolumeKey, masterVolume);
            lookSensitivity = PlayerPrefs.GetFloat(SensitivityKey, lookSensitivity);
            targetFrameRate = PlayerPrefs.GetInt(FrameRateKey, targetFrameRate);
            ApplySettings();
        }

        public void SetMasterVolume(float value)
        {
            masterVolume = Mathf.Clamp01(value);
            var audio = Audio.AudioFeedbackManager.Instance;
            if (audio != null) audio.SetMasterVolume(masterVolume);
        }

        public void SetLookSensitivity(float value)
        {
            lookSensitivity = Mathf.Clamp(value, 0.03f, 0.5f);
            var camera = FindObjectOfType<ThirdPersonCamera>();
            if (camera != null) camera.SetSensitivity(lookSensitivity);
        }

        public void SetQualityLevel(int level)
        {
            if (QualitySettings.names == null || QualitySettings.names.Length == 0) return;
            QualitySettings.SetQualityLevel(Mathf.Clamp(level, 0, QualitySettings.names.Length - 1), true);
        }

        public void SetTargetFrameRate(int value)
        {
            targetFrameRate = Mathf.Clamp(value, 30, 120);
            Application.targetFrameRate = targetFrameRate;
        }

        public void Save()
        {
            PlayerPrefs.SetFloat(VolumeKey, masterVolume);
            PlayerPrefs.SetFloat(SensitivityKey, lookSensitivity);
            PlayerPrefs.SetInt(QualityKey, QualitySettings.GetQualityLevel());
            PlayerPrefs.SetInt(FrameRateKey, targetFrameRate);
            PlayerPrefs.Save();
        }

        public void ResetDefaults()
        {
            SetMasterVolume(1f);
            SetLookSensitivity(0.12f);
            SetTargetFrameRate(60);
            if (QualitySettings.names != null && QualitySettings.names.Length > 0)
                SetQualityLevel(QualitySettings.names.Length - 1);
            Save();
        }

        private void ApplySettings()
        {
            SetMasterVolume(masterVolume);
            SetLookSensitivity(lookSensitivity);
            SetTargetFrameRate(targetFrameRate);
            int savedQuality = PlayerPrefs.GetInt(QualityKey, QualitySettings.GetQualityLevel());
            SetQualityLevel(savedQuality);
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }
    }
}
