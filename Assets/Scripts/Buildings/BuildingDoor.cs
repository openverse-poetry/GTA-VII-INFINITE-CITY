using UnityEngine;
using UnityEngine.Events;
using InfiniteCity.Buildings;

namespace InfiniteCity.Buildings
{
    [DisallowMultipleComponent]
    public sealed class BuildingDoor : MonoBehaviour
    {
        [Header("Access")]
        [SerializeField] BuildingAccessState access = BuildingAccessState.Locked;
        [SerializeField] string requiredKeyId;
        [SerializeField] bool canLockpick = true;
        [SerializeField] float lockpickSeconds = 5f;
        [SerializeField] float forceRequired = 30f;

        [Header("Physical response")]
        [SerializeField] DoorDamageState damage;
        [SerializeField] float durability = 100f;
        [SerializeField] Rigidbody doorBody;
        [SerializeField] Collider blockingCollider;
        [SerializeField] UnityEvent onOpened;
        [SerializeField] UnityEvent onBreached;
        float lockpickProgress;

        public BuildingAccessState Access => access;
        public DoorDamageState Damage => damage;
        public bool IsPassable => access == BuildingAccessState.Open || access == BuildingAccessState.Breached;

        public bool TryUseKey(string keyId)
        {
            if (access != BuildingAccessState.Locked || string.IsNullOrEmpty(requiredKeyId) || keyId != requiredKeyId)
                return false;
            Open();
            return true;
        }

        public bool BeginLockpick()
        {
            if (access != BuildingAccessState.Locked || !canLockpick) return false;
            lockpickProgress = 0f;
            return true;
        }

        public bool AdvanceLockpick(float deltaSeconds, bool correctInput)
        {
            if (access != BuildingAccessState.Locked || !canLockpick || !correctInput) return false;
            lockpickProgress += Mathf.Max(0f, deltaSeconds);
            if (lockpickProgress < lockpickSeconds) return false;
            Open();
            return true;
        }

        public bool ApplyImpact(float impact)
        {
            if (IsPassable || impact <= 0f) return false;
            durability -= impact;
            damage = durability <= 0f ? DoorDamageState.Broken : DoorDamageState.Damaged;
            if (durability > 0f) return false;
            access = BuildingAccessState.Breached;
            if (blockingCollider) blockingCollider.enabled = false;
            if (doorBody)
            {
                doorBody.isKinematic = false;
                doorBody.AddForce(transform.forward * Mathf.Clamp(impact, forceRequired, forceRequired * 4f), ForceMode.Impulse);
            }
            onBreached?.Invoke();
            return true;
        }

        public void Open()
        {
            if (IsPassable) return;
            access = BuildingAccessState.Open;
            if (blockingCollider) blockingCollider.enabled = false;
            onOpened?.Invoke();
        }

        public void CloseAndLock()
        {
            access = BuildingAccessState.Locked;
            damage = DoorDamageState.Intact;
            durability = 100f;
            if (blockingCollider) blockingCollider.enabled = true;
        }
    }
}