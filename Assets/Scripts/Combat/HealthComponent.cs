using UnityEngine;

namespace GTAIndonesia.Combat
{
    public sealed class HealthComponent : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float health = 100f;
        public float Health => health;
        public float MaxHealth => maxHealth;
        public bool IsDead => health <= 0f;

        public void ApplyDamage(float damage)
        {
            if (damage <= 0f || IsDead) return;
            health = Mathf.Max(0f, health - damage);
            if (IsDead) SendMessage("OnDeath", SendMessageOptions.DontRequireReceiver);
        }

        public void Heal(float amount) { if (amount > 0f) health = Mathf.Min(maxHealth, health + amount); }
        public void SetHealth(float value) { health = Mathf.Clamp(value, 0f, maxHealth); }
    }
}
