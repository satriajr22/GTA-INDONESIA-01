using UnityEngine;

namespace GTAIndonesia.World
{
    /// <summary>Simple scene day/night cycle. Add to a scene object and assign its directional sun.</summary>
    public sealed class DayNightCycle : MonoBehaviour
    {
        [SerializeField] private Light sun;
        [SerializeField, Min(1f)] private float fullDaySeconds = 600f;
        [SerializeField, Range(0f, 1f)] private float timeOfDay = 0.3f;
        [SerializeField] private Gradient sunColor = new Gradient();
        [SerializeField] private AnimationCurve sunIntensity = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        [SerializeField, Range(0f, 2f)] private float maximumSunIntensity = 1.2f;
        [SerializeField] private bool runAutomatically = true;

        public float TimeOfDay => timeOfDay;
        public bool IsNight => timeOfDay < 0.23f || timeOfDay > 0.77f;

        private void Update()
        {
            if (runAutomatically && fullDaySeconds > 0f)
                timeOfDay = Mathf.Repeat(timeOfDay + Time.deltaTime / fullDaySeconds, 1f);
            ApplyLighting();
        }

        public void SetTime(float normalizedTime)
        {
            timeOfDay = Mathf.Repeat(normalizedTime, 1f);
            ApplyLighting();
        }

        private void ApplyLighting()
        {
            if (sun == null) return;
            float solarAngle = timeOfDay * 360f - 90f;
            sun.transform.rotation = Quaternion.Euler(solarAngle, 170f, 0f);
            float daylight = Mathf.Clamp01(sunIntensity.Evaluate(timeOfDay));
            sun.intensity = daylight * maximumSunIntensity;
            if (sunColor != null) sun.color = sunColor.Evaluate(timeOfDay);
            RenderSettings.ambientIntensity = Mathf.Lerp(0.25f, 1f, daylight);
        }
    }
}
