using System;
using UnityEngine;

namespace GTAIndonesia.World
{
    /// <summary>Schedules weighted weather changes and exposes the next forecast for HUDs or gameplay.</summary>
    [DisallowMultipleComponent]
    public sealed class WeatherForecastController : MonoBehaviour
    {
        [Serializable]
        private sealed class WeatherWeight
        {
            public WeatherSystem.Weather weather = WeatherSystem.Weather.Clear;
            [Min(0f)] public float weight = 1f;
        }

        [SerializeField] private WeatherSystem weatherSystem;
        [SerializeField] private WeatherWeight[] weatherWeights;
        [SerializeField, Min(30f)] private float minimumWeatherDuration = 90f;
        [SerializeField, Min(30f)] private float maximumWeatherDuration = 240f;
        [SerializeField] private int randomSeed = 1901;
        [SerializeField] private bool showForecast = true;

        private System.Random random;
        private WeatherSystem.Weather currentWeather;
        private WeatherSystem.Weather forecastWeather;
        private float timeUntilChange;
        private GUIStyle style;

        public WeatherSystem.Weather CurrentWeather => currentWeather;
        public WeatherSystem.Weather ForecastWeather => forecastWeather;
        public float TimeUntilChange => Mathf.Max(0f, timeUntilChange);
        public event Action<WeatherSystem.Weather, WeatherSystem.Weather> WeatherChanged;

        private void Awake()
        {
            if (weatherSystem == null) weatherSystem = FindObjectOfType<WeatherSystem>();
            random = new System.Random(randomSeed);
        }

        private void Start()
        {
            if (weatherSystem == null)
            {
                Debug.LogWarning("[WeatherForecastController] Assign a WeatherSystem to enable scheduled weather changes.", this);
                enabled = false;
                return;
            }
            currentWeather = weatherSystem.CurrentWeather;
            ScheduleNextWeather();
        }

        private void Update()
        {
            timeUntilChange -= Time.deltaTime;
            if (timeUntilChange > 0f) return;

            var previous = currentWeather;
            currentWeather = forecastWeather;
            weatherSystem.SetWeather(currentWeather);
            WeatherChanged?.Invoke(previous, currentWeather);
            ScheduleNextWeather();
        }

        /// <summary>Immediately applies a weather type and restarts the forecast timer.</summary>
        public void SetWeatherNow(WeatherSystem.Weather weather)
        {
            if (weatherSystem == null) return;
            var previous = currentWeather;
            currentWeather = weather;
            weatherSystem.SetWeather(weather);
            WeatherChanged?.Invoke(previous, currentWeather);
            ScheduleNextWeather();
        }

        private void ScheduleNextWeather()
        {
            forecastWeather = ChooseNextWeather();
            float minimum = Mathf.Max(30f, minimumWeatherDuration);
            float maximum = Mathf.Max(minimum, maximumWeatherDuration);
            timeUntilChange = minimum + (float)random.NextDouble() * (maximum - minimum);
        }

        private WeatherSystem.Weather ChooseNextWeather()
        {
            if (weatherWeights == null || weatherWeights.Length == 0)
                return (WeatherSystem.Weather)random.Next(Enum.GetValues(typeof(WeatherSystem.Weather)).Length);

            float totalWeight = 0f;
            foreach (var entry in weatherWeights)
                if (entry != null && entry.weight > 0f && entry.weather != currentWeather) totalWeight += entry.weight;
            if (totalWeight <= 0f) return currentWeather;

            double choice = random.NextDouble() * totalWeight;
            foreach (var entry in weatherWeights)
            {
                if (entry == null || entry.weight <= 0f || entry.weather == currentWeather) continue;
                choice -= entry.weight;
                if (choice <= 0d) return entry.weather;
            }
            return currentWeather;
        }

        private void OnGUI()
        {
            if (!showForecast || weatherSystem == null) return;
            if (style == null)
                style = new GUIStyle(GUI.skin.label) { fontSize = 14, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };
            string now = WeatherLabel(currentWeather);
            string next = WeatherLabel(forecastWeather);
            int seconds = Mathf.CeilToInt(TimeUntilChange);
            string countdown = string.Format("{0:00}:{1:00}", seconds / 60, seconds % 60);
            GUI.color = new Color(0f, 0f, 0f, 0.72f);
            GUI.Box(new Rect(Screen.width * 0.5f - 115f, 62f, 230f, 50f), GUIContent.none);
            GUI.color = Color.white;
            GUI.Label(new Rect(Screen.width * 0.5f - 108f, 66f, 216f, 42f), now + "  →  " + next + " dalam " + countdown, style);
        }

        private static string WeatherLabel(WeatherSystem.Weather weather)
        {
            switch (weather)
            {
                case WeatherSystem.Weather.Cloudy: return "Berawan";
                case WeatherSystem.Weather.Rain: return "Hujan";
                case WeatherSystem.Weather.Storm: return "Badai";
                default: return "Cerah";
            }
        }
    }
}
