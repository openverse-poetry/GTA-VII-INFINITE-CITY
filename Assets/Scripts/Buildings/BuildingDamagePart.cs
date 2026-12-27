using UnityEngine;
using UnityEngine.Events;

namespace InfiniteCity.Buildings
{
    public enum StructuralRole { Decorative, Furniture, Window, Partition, LoadBearing }

    [DisallowMultipleComponent]
    public sealed class BuildingDamagePart : MonoBehaviour
    {
        [SerializeField] StructuralRole role = StructuralRole.Decorative;
        [SerializeField, Min(1f)] float hitPoints = 40f;
        [SerializeField] GameObject intactVisual;
        [SerializeField] GameObject damagedVisual;
        [SerializeField] GameObject destroyedVisual;
        [SerializeField] Collider collision;
        [SerializeField] Rigidbody debrisPrefab;
        [SerializeField] UnityEvent onDamaged;
        [SerializeField] UnityEvent onDestroyed;
        bool destroyed;

        public StructuralRole Role => role;
        public float HitPoints => hitPoints;
        public bool IsDestroyed => destroyed;

        public void ApplyDamage(float amount, Vector3 impulse, Vector3 point)
        {
            if (destroyed || amount <= 0f) return;
            hitPoints -= amount;
            onDamaged?.Invoke();
            if (hitPoints > 0f)
            {
                if (damagedVisual) damagedVisual.SetActive(true);
                return;
            }
            destroyed = true;
            if (intactVisual) intactVisual.SetActive(false);
            if (damagedVisual) damagedVisual.SetActive(false);
            if (destroyedVisual) destroyedVisual.SetActive(true);
            if (collision) collision.enabled = false;

            // Structural supports do not vanish automatically: collapse is handled by the building integrity system.
            if (role != StructuralRole.LoadBearing && debrisPrefab)
            {
                var debris = Instantiate(debrisPrefab, point, Random.rotation);
                debris.AddForceAtPosition(impulse, point, ForceMode.Impulse);
            }
            onDestroyed?.Invoke();
        }
    }
}