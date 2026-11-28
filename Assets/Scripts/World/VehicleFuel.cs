using UnityEngine;

namespace GTAIndonesia.World
{
    /// <summary>Lightweight fuel state for a vehicle. Attach to the same object as VehicleController.</summary>
    [DisallowMultipleComponent]
    public sealed class VehicleFuel : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float capacity = 60f;
        [SerializeField] private float fuel = 60f;
        [SerializeField, Min(0f)] private float consumptionPerSecond = 0.08f;
        private GTAIndonesia.Vehicles.VehicleController vehicle;

        public float Fuel => fuel;
        public float Capacity => capacity;
        public bool IsEmpty => fuel <= 0f;

        private void Awake()
        {
            vehicle = GetComponent<GTAIndonesia.Vehicles.VehicleController>();
            fuel = Mathf.Clamp(fuel, 0f, capacity);
        }

        private void Update()
        {
            if (vehicle != null && vehicle.EngineRunning && fuel > 0f)
                fuel = Mathf.Max(0f, fuel - consumptionPerSecond * Time.deltaTime);
        }

        public void Refuel(float amount)
        {
            if (amount > 0f) fuel = Mathf.Min(capacity, fuel + amount);
        }

        public void FillUp() { fuel = capacity; }
    }
}
