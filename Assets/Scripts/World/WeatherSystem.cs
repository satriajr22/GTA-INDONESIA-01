using UnityEngine;

namespace GTAIndonesia.World
{
    public sealed class WeatherSystem : MonoBehaviour
    {
        public enum Weather { Clear, Cloudy, Rain, Storm }

        [SerializeField] private Weather currentWeather = Weather.Clear;
        [SerializeField] private ParticleSystem rainParticles;
        [SerializeField] private AudioSource weatherAudio;
        [SerializeField] private AudioClip rainClip;
        [SerializeField] private AudioClip stormClip;
        [SerializeField] private Light sun;
        [SerializeField, Range(0.05f, 1f)] private float cloudyLightMultiplier = 0.7f;
        [SerializeField, Range(0f, 1f)] private float fogAmount = 0.01f;

        private float originalSunIntensity;
        private bool hasSunIntensity;

        public Weather CurrentWeather => currentWeather;

        private void Awake()
        {
            if (sun != null) { originalSunIntensity = sun.intensity; hasSunIntensity = true; }
            ApplyWeather();
        }

        public void SetWeather(Weather weather)
        {
            currentWeather = weather;
            ApplyWeather();
        }

        private void ApplyWeather()
        {
            bool wet = currentWeather == Weather.Rain || currentWeather == Weather.Storm;
            if (rainParticles != null)
            {
                if (wet && !rainParticles.isPlaying) rainParticles.Play();
                else if (!wet && rainParticles.isPlaying) rainParticles.Stop();
                var emission = rainParticles.emission;
                emission.rateOverTime = currentWeather == Weather.Storm ? 110f : currentWeather == Weather.Rain ? 55f : 0f;
            }

            if (hasSunIntensity && sun != null)
                sun.intensity = originalSunIntensity * (currentWeather == Weather.Clear ? 1f : cloudyLightMultiplier);

            RenderSettings.fog = currentWeather != Weather.Clear;
            RenderSettings.fogDensity = currentWeather == Weather.Storm ? fogAmount * 1.6f : fogAmount;

            if (weatherAudio != null)
            {
                AudioClip clip = currentWeather == Weather.Storm ? stormClip : wet ? rainClip : null;
                if (weatherAudio.clip != clip)
                {
                    weatherAudio.Stop();
                    weatherAudio.clip = clip;
                    if (clip != null) weatherAudio.Play();
                }
            }
        }
    }
}
