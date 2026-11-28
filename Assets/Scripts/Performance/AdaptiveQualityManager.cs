using UnityEngine;

namespace GTAIndonesia.Performance
{
    /// <summary>Optional frame-time based quality adjustment. Configure valid quality levels in Project Settings.</summary>
    public sealed class AdaptiveQualityManager : MonoBehaviour
    {
        [SerializeField] private bool enabledAtRuntime = true;
        [SerializeField] private bool disableOnMobile = false;
        [SerializeField, Min(1)] private int targetFrameRate = 60;
        [SerializeField, Min(5)] private int minimumSamples = 30;
        [SerializeField, Min(0.5f)] private float evaluationInterval = 3f;
        [SerializeField, Range(10f, 60f)] private float lowerFpsThreshold = 25f;
        [SerializeField, Range(20f, 120f)] private float upperFpsThreshold = 52f;
        [SerializeField, Min(0.25f)] private float changeCooldown = 8f;
        private float elapsed;
        private float accumulatedDelta;
        private int samples;
        private float nextChangeTime;

        private void Awake()
        {
            Application.targetFrameRate = Mathf.Max(1, targetFrameRate);
            if (disableOnMobile && Application.isMobilePlatform) enabledAtRuntime = false;
        }

        private void Update()
        {
            if (!enabledAtRuntime) return;
            elapsed += Time.unscaledDeltaTime;
            accumulatedDelta += Time.unscaledDeltaTime;
            samples++;
            if (elapsed < evaluationInterval || samples < minimumSamples) return;

            float averageFps = samples / Mathf.Max(0.001f, accumulatedDelta);
            elapsed = 0f;
            accumulatedDelta = 0f;
            samples = 0;
            if (Time.unscaledTime < nextChangeTime || QualitySettings.names.Length < 2) return;

            int current = QualitySettings.GetQualityLevel();
            if (averageFps < lowerFpsThreshold && current > 0)
            {
                QualitySettings.SetQualityLevel(current - 1, true);
                nextChangeTime = Time.unscaledTime + changeCooldown;
            }
            else if (averageFps > upperFpsThreshold && current < QualitySettings.names.Length - 1)
            {
                QualitySettings.SetQualityLevel(current + 1, true);
                nextChangeTime = Time.unscaledTime + changeCooldown;
            }
        }
    }
}
