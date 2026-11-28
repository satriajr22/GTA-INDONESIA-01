using UnityEngine;

namespace GTAIndonesia.Police
{
    /// <summary>Arrest handling and safe respawn. Configure a respawn point in the Inspector.</summary>
    public sealed class ArrestSystem : MonoBehaviour
    {
        [SerializeField] private Transform respawnPoint;
        [SerializeField] private int finePerWantedLevel = 150;
        private static bool arrestInProgress;

        public static void TryArrest(Transform player)
        {
            if (arrestInProgress || player == null) return;
            var handler = FindObjectOfType<ArrestSystem>();
            if (handler != null) handler.Arrest(player);
        }

        private void Arrest(Transform player)
        {
            if (arrestInProgress) return;
            arrestInProgress = true;
            int level = WantedSystem.Instance != null ? WantedSystem.Instance.WantedLevel : 0;
            int fine = Mathf.Max(0, level * finePerWantedLevel);
            if (GTAIndonesia.Economy.EconomySystem.Instance != null)
                GTAIndonesia.Economy.EconomySystem.Instance.TrySpend(fine);
            WantedSystem.Instance?.ClearWanted();

            if (respawnPoint != null) player.position = respawnPoint.position;
            else player.position = new Vector3(0f, 2f, -5f);
            var health = player.GetComponentInChildren<GTAIndonesia.Combat.HealthComponent>();
            if (health != null) health.Heal(10000f);
            arrestInProgress = false;
        }
    }
}
