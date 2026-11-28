using System;
using UnityEngine;

namespace GTAIndonesia.Police
{
    public sealed class WantedSystem : MonoBehaviour
    {
        public static WantedSystem Instance { get; private set; }
        [SerializeField, Range(0, 5)] private int wantedLevel;
        [SerializeField] private float heatDecayDelay = 25f;
        [SerializeField] private float heatDecayPerSecond = 0.1f;
        [SerializeField] private float heat;
        public int WantedLevel => wantedLevel;
        public float Heat => heat;
        public event Action<int> WantedLevelChanged;
        private float lastCrimeTime;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void Update()
        {
            if (wantedLevel <= 0 || Time.time < lastCrimeTime + heatDecayDelay) return;
            heat = Mathf.Max(0f, heat - heatDecayPerSecond * Time.deltaTime);
            int level = Mathf.Clamp(Mathf.CeilToInt(heat / 100f), 0, 5);
            if (level != wantedLevel) SetLevel(level);
        }

        public void ReportCrime(float severity = 20f)
        {
            if (severity <= 0f) return;
            heat = Mathf.Clamp(heat + severity, 0f, 500f);
            lastCrimeTime = Time.time;
            SetLevel(Mathf.Clamp(Mathf.CeilToInt(heat / 100f), 1, 5));
        }

        public void ClearWanted() { heat = 0f; SetLevel(0); }

        public void RestoreState(int level, float restoredHeat)
        {
            heat = Mathf.Clamp(restoredHeat, 0f, 500f);
            lastCrimeTime = Time.time;
            SetLevel(Mathf.Clamp(level, 0, 5));
        }

        private void SetLevel(int value)
        {
            if (wantedLevel == value) return;
            wantedLevel = value;
            WantedLevelChanged?.Invoke(wantedLevel);
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }
    }
}
