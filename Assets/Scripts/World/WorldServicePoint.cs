using UnityEngine;

namespace GTAIndonesia.World
{
    /// <summary>Service point usable through WorldInteraction. Add a trigger collider for visible site feedback if desired.</summary>
    public sealed class WorldServicePoint : MonoBehaviour
    {
        public enum ServiceType { Hospital, Mechanic, GasStation, ConvenienceStore }

        [SerializeField] private ServiceType service = ServiceType.Hospital;
        [SerializeField] private int price = 100;
        [SerializeField] private int fuelPrice = 50;
        [SerializeField] private int fuelUnits = 20;
        [SerializeField] private float healAmount = 100f;
        [SerializeField] private string displayName = "Layanan";

        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? service.ToString() : displayName;
        public string Prompt => service == ServiceType.GasStation ? "Isi bensin" : service == ServiceType.ConvenienceStore ? "Beli paket" : service == ServiceType.Mechanic ? "Perbaiki kendaraan" : "Pulihkan kesehatan";

        public bool Interact(GameObject actor)
        {
            if (actor == null) return false;
            var economy = GTAIndonesia.Economy.EconomySystem.Instance;
            switch (service)
            {
                case ServiceType.Hospital:
                {
                    var health = actor.GetComponentInChildren<GTAIndonesia.Combat.HealthComponent>();
                    if (health == null || health.Health >= 100f || economy == null || !economy.TrySpend(price)) return false;
                    health.Heal(healAmount);
                    return true;
                }
                case ServiceType.Mechanic:
                {
                    var vehicle = FindNearbyVehicle(actor.transform.position);
                    if (vehicle == null || economy == null || !economy.TrySpend(price)) return false;
                    vehicle.Repair();
                    return true;
                }
                case ServiceType.GasStation:
                {
                    var vehicle = FindNearbyVehicle(actor.transform.position);
                    if (vehicle == null || economy == null || !economy.TrySpend(fuelPrice)) return false;
                    var fuel = vehicle.GetComponent<VehicleFuel>();
                    if (fuel == null) fuel = vehicle.gameObject.AddComponent<VehicleFuel>();
                    fuel.Refuel(fuelUnits);
                    return true;
                }
                case ServiceType.ConvenienceStore:
                {
                    var item = GetComponent<GTAIndonesia.Economy.PurchaseItem>();
                    return item != null && item.Purchase();
                }
                default: return false;
            }
        }

        private static GTAIndonesia.Vehicles.VehicleController FindNearbyVehicle(Vector3 position)
        {
            var colliders = Physics.OverlapSphere(position, 6f);
            GTAIndonesia.Vehicles.VehicleController closest = null;
            float best = float.MaxValue;
            foreach (var collider in colliders)
            {
                var candidate = collider.GetComponentInParent<GTAIndonesia.Vehicles.VehicleController>();
                if (candidate == null) continue;
                float distance = (candidate.transform.position - position).sqrMagnitude;
                if (distance < best) { best = distance; closest = candidate; }
            }
            return closest;
        }
    }
}
