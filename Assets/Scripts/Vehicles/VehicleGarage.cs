using UnityEngine;

namespace GTAIndonesia.Vehicles
{
    /// <summary>Drive into a trigger-zone marked as a garage to repair vehicle durability.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class VehicleGarage : MonoBehaviour
    {
        [SerializeField] private bool repairOnEnter = true;
        [SerializeField] private AudioSource repairSound;

        private void Reset()
        {
            var trigger = GetComponent<Collider>();
            trigger.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!repairOnEnter) return;
            var vehicle = other.GetComponentInParent<VehicleController>();
            if (vehicle == null) return;
            vehicle.Repair();
            if (repairSound != null) repairSound.Play();
        }
    }
}
