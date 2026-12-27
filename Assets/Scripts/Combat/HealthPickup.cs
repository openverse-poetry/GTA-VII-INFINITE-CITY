using UnityEngine;

namespace InfiniteCity.Combat
{
    [RequireComponent(typeof(Collider))]
    public sealed class HealthPickup : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float healing = 35f;
        [SerializeField] private bool destroyAfterUse = true;
        private void Reset() { GetComponent<Collider>().isTrigger = true; }
        private void OnTriggerEnter(Collider other)
        {
            Damageable health = other.GetComponentInParent<Damageable>();
            if (!health || health.IsDead || health.NormalizedHealth >= .999f) return;
            health.Heal(healing);
            if (destroyAfterUse) Destroy(gameObject);
        }
    }
}