using UnityEngine;

namespace GTAIndonesia.Economy
{
    public sealed class PropertyPurchase : MonoBehaviour
    {
        [SerializeField] private string propertyId = "starter_home";
        [SerializeField] private int price = 5000;
        [SerializeField] private bool garage;

        public bool Purchase()
        {
            string key = "GTAIndonesia.Property." + propertyId;
            if (PlayerPrefs.GetInt(key, 0) == 1) return true;
            if (EconomySystem.Instance == null || !EconomySystem.Instance.TrySpend(price)) return false;
            PlayerPrefs.SetInt(key, 1);
            if (garage) PlayerPrefs.SetInt("GTAIndonesia.Garage." + propertyId, 1);
            PlayerPrefs.Save();
            return true;
        }

        public bool IsOwned => PlayerPrefs.GetInt("GTAIndonesia.Property." + propertyId, 0) == 1;
    }
}
