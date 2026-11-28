using UnityEngine;

namespace GTAIndonesia.Combat
{
    public sealed class MeleeAttack : MonoBehaviour
    {
        [SerializeField] private float range = 1.8f;
        [SerializeField] private float damage = 20f;
        [SerializeField] private float cooldown = 0.6f;
        [SerializeField] private KeyCode attackKey = KeyCode.F;
        [SerializeField] private Transform attackOrigin;
        private float nextAttackTime;

        private void Update()
        {
            bool attack = Input.GetKeyDown(attackKey);
            if (MobileControls.Instance != null) attack |= MobileControls.Instance.ConsumeAttack();
            if (attack && Time.time >= nextAttackTime) Attack();
        }

        private void Attack()
        {
            nextAttackTime = Time.time + cooldown;
            Vector3 origin = attackOrigin != null ? attackOrigin.position : transform.position + Vector3.up;
            Vector3 direction = transform.forward;
            if (Physics.SphereCast(origin, 0.35f, direction, out RaycastHit hit, range))
            {
                var health = hit.collider.GetComponentInParent<HealthComponent>();
                if (health != null && health.transform != transform) health.ApplyDamage(damage);
            }
        }
    }
}
