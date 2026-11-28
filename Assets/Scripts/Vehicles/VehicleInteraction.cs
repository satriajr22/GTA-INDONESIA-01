using UnityEngine;

namespace GTAIndonesia.Vehicles
{
    [DisallowMultipleComponent]
    public sealed class VehicleInteraction : MonoBehaviour
    {
        [SerializeField] private float enterRadius = 3f;

        private VehicleController entered;

        private void Update()
        {
            bool request = Input.GetKeyDown(KeyCode.E);
            if (MobileControls.Instance != null)
                request |= MobileControls.Instance.ConsumeEnterExit();
            if (!request) return;

            if (entered != null)
            {
                if (entered.TryExit())
                {
                    entered = null;
                    var orbit = Camera.main != null ? Camera.main.GetComponent<GTAIndonesia.ThirdPersonCamera>() : null;
                    orbit?.SetTarget(transform);
                }
                return;
            }

            foreach (var hit in Physics.OverlapSphere(transform.position, enterRadius))
            {
                var vehicle = hit.GetComponentInParent<VehicleController>();
                if (vehicle == null || vehicle.IsOccupied) continue;

                if (vehicle.TryEnter(transform))
                {
                    entered = vehicle;
                    var orbit = Camera.main != null ? Camera.main.GetComponent<GTAIndonesia.ThirdPersonCamera>() : null;
                    orbit?.SetTarget(vehicle.transform);
                }
                break;
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, enterRadius);
        }
    }
}
