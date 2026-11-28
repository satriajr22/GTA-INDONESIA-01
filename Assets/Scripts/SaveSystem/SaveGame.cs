using UnityEngine;

namespace GTAIndonesia
{
    public sealed class SaveGame
    {
        public Vector3 PlayerPosition;
        public float CurrentHealth = 100f;
        public int Money;
        public string[] CompletedMissions;

        public static SaveGame Current { get; private set; } = new SaveGame();

        public static void Save(SaveGame data)
        {
            Current = data;
            PlayerPrefs.SetString("GTAIndonesia.Save", JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }

        public static SaveGame Load()
        {
            if (!PlayerPrefs.HasKey("GTAIndonesia.Save")) return new SaveGame();
            return JsonUtility.FromJson<SaveGame>(
                PlayerPrefs.GetString("GTAIndonesia.Save"));
        }
    }
}
