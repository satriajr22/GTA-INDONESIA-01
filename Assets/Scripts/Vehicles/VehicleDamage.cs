using UnityEngine;

namespace GTAIndonesia.Vehicles
{
    /// <summary>Durability model for collision damage; attach alongside VehicleController.</summary>
    public sealed class VehicleDamage : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float maxDurability = 100f;
        [SerializeField] private float durability = 100f;
        [SerializeField, Min(0f)] private float damagePerImpactSpeed = 1.2f;
        [SerializeField, Min(0f)] private float disableThreshold = 0f;
        public float Durability => durability;
        public bool IsDisabled => durability <= disableThreshold;

        public void ApplyImpact(float impactSpeed, float damageScale = 1f)
        {
            if (impactSpeed <= 0f || IsDisabled) return;
            durability = Mathf.Clamp(durability - impactSpeed * damagePerImpactSpeed * Mathf.Max(0f, damageScale), 0f, maxDurability);
        }

        public void Repair() { durability = maxDurability; }
    }
}
