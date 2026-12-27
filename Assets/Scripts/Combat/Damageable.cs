using System;
using UnityEngine;

namespace InfiniteCity.Combat
{
    /// <summary>Reusable health component with damage filtering, death and recovery events.</summary>
    public sealed class Damageable : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float maximumHealth = 100f;
        [SerializeField] private bool destroyOnDeath;
        [SerializeField] private bool invulnerable;
        public float Health { get; private set; }
        public float NormalizedHealth => maximumHealth <= 0f ? 0f : Health / maximumHealth;
        public bool IsDead { get; private set; }
        public event Action<float, float> HealthChanged;
        public event Action<GameObject> Died;
        private void Awake() { Health = maximumHealth; }
        public bool ApplyDamage(float amount, GameObject source)
        {
            if (invulnerable || IsDead || amount <= 0f) return false;
            Health = Mathf.Max(0f, Health - amount);
            HealthChanged?.Invoke(Health, maximumHealth);
            if (Health <= 0f)
            {
                IsDead = true;
                Died?.Invoke(source);
                if (destroyOnDeath) Destroy(gameObject);
            }
            return true;
        }
        public void Heal(float amount)
        {
            if (IsDead || amount <= 0f) return;
            float previous = Health;
            Health = Mathf.Min(maximumHealth, Health + amount);
            if (!Mathf.Approximately(previous, Health)) HealthChanged?.Invoke(Health, maximumHealth);
        }
        public void Revive(float healthFraction = 1f)
        {
            IsDead = false;
            Health = maximumHealth * Mathf.Clamp01(healthFraction);
            HealthChanged?.Invoke(Health, maximumHealth);
        }
        public void SetInvulnerable(bool value) { invulnerable = value; }
    }
}