using System;
using UnityEngine;

namespace GTAIndonesia.SaveSystem
{
    /// <summary>Expanded versioned save model for player, economy, wanted level and mission progress.</summary>
    [Serializable]
    public sealed class GameSaveData
    {
        public int version = 1;
        public float playerX, playerY, playerZ;
        public float health = 100f;
        public int money;
        public int wantedLevel;
        public float wantedHeat;
        public int activeMissionIndex = -1;
        public bool activeMissionCompleted;
        public string[] completedMissionIds = Array.Empty<string>();
        public string savedAtUtc;
    }

    public static class SaveSlotService
    {
        private const string SlotPrefix = "GTAIndonesia.SaveSlot.";
        public const int SlotCount = 3;
        public static event Action<int> SlotSaved;
        public static event Action<int> SlotLoaded;

        public static bool HasSlot(int slot)
        {
            return IsValidSlot(slot) && PlayerPrefs.HasKey(Key(slot));
        }

        public static bool Save(int slot)
        {
            if (!IsValidSlot(slot)) return false;
            var player = UnityEngine.Object.FindObjectOfType<PlayerController>();
            if (player == null) return false;
            var health = player.GetComponentInChildren<Combat.HealthComponent>();
            var wanted = Police.WantedSystem.Instance;
            var mission = UnityEngine.Object.FindObjectOfType<Missions.MissionSystem>();
            var data = new GameSaveData
            {
                playerX = player.transform.position.x,
                playerY = player.transform.position.y,
                playerZ = player.transform.position.z,
                health = health != null ? health.Health : 100f,
                money = Economy.EconomySystem.Instance != null ? Economy.EconomySystem.Instance.Money : 0,
                wantedLevel = wanted != null ? wanted.WantedLevel : 0,
                wantedHeat = wanted != null ? wanted.Heat : 0f,
                activeMissionIndex = mission != null ? mission.ActiveIndex : -1,
                activeMissionCompleted = mission != null && mission.IsCompleted,
                completedMissionIds = mission != null ? mission.GetCompletedMissionIds() : Array.Empty<string>(),
                savedAtUtc = DateTime.UtcNow.ToString("o")
            };
            PlayerPrefs.SetString(Key(slot), JsonUtility.ToJson(data));
            PlayerPrefs.Save();
            SlotSaved?.Invoke(slot);
            return true;
        }

        public static bool Load(int slot)
        {
            if (!HasSlot(slot)) return false;
            GameSaveData data;
            try { data = JsonUtility.FromJson<GameSaveData>(PlayerPrefs.GetString(Key(slot))); }
            catch (Exception) { return false; }
            if (data == null || data.version != 1) return false;

            var player = UnityEngine.Object.FindObjectOfType<PlayerController>();
            if (player != null)
            {
                player.transform.position = new Vector3(data.playerX, data.playerY, data.playerZ);
                var health = player.GetComponentInChildren<Combat.HealthComponent>();
                if (health != null) health.SetHealth(data.health);
            }
            if (Economy.EconomySystem.Instance != null) Economy.EconomySystem.Instance.SetMoney(data.money);
            if (Police.WantedSystem.Instance != null) Police.WantedSystem.Instance.RestoreState(data.wantedLevel, data.wantedHeat);
            var mission = UnityEngine.Object.FindObjectOfType<Missions.MissionSystem>();
            if (mission != null) mission.RestoreProgress(data.activeMissionIndex, data.activeMissionCompleted, data.completedMissionIds);
            SlotLoaded?.Invoke(slot);
            return true;
        }

        public static string GetSavedAt(int slot)
        {
            if (!HasSlot(slot)) return string.Empty;
            try
            {
                var data = JsonUtility.FromJson<GameSaveData>(PlayerPrefs.GetString(Key(slot)));
                return data != null ? data.savedAtUtc : string.Empty;
            }
            catch (Exception) { return string.Empty; }
        }

        private static bool IsValidSlot(int slot) => slot >= 0 && slot < SlotCount;
        private static string Key(int slot) => SlotPrefix + slot;
    }
}
