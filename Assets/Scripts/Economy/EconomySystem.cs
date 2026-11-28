using UnityEngine;

namespace GTAIndonesia.Economy
{
    public sealed class EconomySystem : MonoBehaviour
    {
        public static EconomySystem Instance { get; private set; }
        [SerializeField] private int startingMoney = 1000;
        [SerializeField] private int money;
        public int Money => money;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            money = PlayerPrefs.GetInt("GTAIndonesia.Money", startingMoney);
        }

        public bool TrySpend(int amount)
        {
            if (amount < 0 || money < amount) return false;
            money -= amount; Persist(); return true;
        }

        public void AddMoney(int amount)
        {
            if (amount <= 0) return;
            money = (int)Mathf.Min(int.MaxValue, (long)money + amount);
            Persist();
        }

        public void SetMoney(int amount)
        {
            money = Mathf.Max(0, amount);
            Persist();
        }

        private void Persist() { PlayerPrefs.SetInt("GTAIndonesia.Money", money); }
    }
}
