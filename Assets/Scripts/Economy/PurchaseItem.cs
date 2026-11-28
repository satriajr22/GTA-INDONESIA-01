using UnityEngine;

namespace GTAIndonesia.Economy
{
    public sealed class PurchaseItem : MonoBehaviour
    {
        [SerializeField] private string itemId = "basic_item";
        [SerializeField] private int price = 100;
        [SerializeField] private string inventoryKey = "GTAIndonesia.Inventory.";

        public bool Purchase()
        {
            if (EconomySystem.Instance == null || !EconomySystem.Instance.TrySpend(price)) return false;
            string key = inventoryKey + itemId;
            PlayerPrefs.SetInt(key, PlayerPrefs.GetInt(key, 0) + 1);
            PlayerPrefs.Save();
            return true;
        }
    }
}
