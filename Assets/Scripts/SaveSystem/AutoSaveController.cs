using UnityEngine;

namespace GTAIndonesia.SaveSystem
{
    /// <summary>Periodically autosaves to a dedicated slot and saves on pause, focus loss, and quit.</summary>
    [DisallowMultipleComponent]
    public sealed class AutoSaveController : MonoBehaviour
    {
        [SerializeField, Range(0, SaveSlotService.SlotCount - 1)] private int autoSaveSlot = 0;
        [SerializeField, Min(15f)] private float intervalSeconds = 120f;
        [SerializeField] private bool saveOnPause = true;
        [SerializeField] private bool saveOnFocusLoss = true;
        [SerializeField] private bool saveOnQuit = true;
        [SerializeField] private bool persistAcrossScenes = true;
        [SerializeField, Min(1f)] private float minimumSaveSpacing = 5f;

        private static AutoSaveController instance;
        private float nextAutoSave;
        private float lastSaveTime = -1000f;
        private bool savePending;

        private void Awake()
        {
            if (instance != null && instance != this) { Destroy(gameObject); return; }
            instance = this;
            if (persistAcrossScenes) DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            nextAutoSave = Time.unscaledTime + Mathf.Max(15f, intervalSeconds);
        }

        private void Update()
        {
            if (Time.unscaledTime < nextAutoSave) return;
            nextAutoSave = Time.unscaledTime + Mathf.Max(15f, intervalSeconds);
            savePending = true;
            TrySavePending();
        }

        public bool SaveNow()
        {
            if (Time.unscaledTime - lastSaveTime < Mathf.Max(1f, minimumSaveSpacing))
            {
                savePending = true;
                return false;
            }
            bool saved = SaveSlotService.Save(autoSaveSlot);
            if (saved)
            {
                lastSaveTime = Time.unscaledTime;
                savePending = false;
            }
            return saved;
        }

        private void TrySavePending()
        {
            if (!savePending || Time.unscaledTime - lastSaveTime < Mathf.Max(1f, minimumSaveSpacing)) return;
            SaveNow();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused && saveOnPause) SaveNow();
            else if (!paused) TrySavePending();
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused && saveOnFocusLoss) SaveNow();
            else if (focused) TrySavePending();
        }

        private void OnApplicationQuit()
        {
            if (saveOnQuit) SaveNow();
        }

        private void OnDestroy()
        {
            if (instance == this) instance = null;
        }
    }
}
