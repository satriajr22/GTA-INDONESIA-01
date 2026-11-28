using UnityEngine;

namespace GTAIndonesia.SaveSystem
{
    public sealed class SaveGameManager : MonoBehaviour
    {
        [System.Serializable]
        private sealed class PlayerSaveData
        {
            public float x, y, z;
            public int money;
        }

        private const string SaveKey = "GTAIndonesia.PlayerSave";

        public static void SaveNow()
        {
            var player = Object.FindObjectOfType<PlayerController>();
            if (player == null) return;
            var data = new PlayerSaveData
            {
                x = player.transform.position.x,
                y = player.transform.position.y,
                z = player.transform.position.z,
                money = Economy.EconomySystem.Instance != null ? Economy.EconomySystem.Instance.Money : 0
            };
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }

        private void Start()
        {
            if (!PlayerPrefs.HasKey(SaveKey)) return;
            var data = JsonUtility.FromJson<PlayerSaveData>(PlayerPrefs.GetString(SaveKey));
            var player = Object.FindObjectOfType<PlayerController>();
            if (player != null) player.transform.position = new Vector3(data.x, data.y, data.z);
        }
    }
}
