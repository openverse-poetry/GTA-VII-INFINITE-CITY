using UnityEngine;
using UnityEngine.Events;

namespace InfiniteCity.Buildings
{
    public sealed class BuildingEntryController : MonoBehaviour
    {
        [SerializeField] BuildingDoor door;
        [SerializeField] BuildingInterior interior;
        [SerializeField] Transform exteriorExit;
        [SerializeField] UnityEvent onEntry;
        [SerializeField] UnityEvent onExit;

        public bool TryEnter()
        {
            if (!door || !interior || !door.IsPassable) return false;
            interior.Enter();
            onEntry?.Invoke();
            return true;
        }

        public void Exit()
        {
            if (interior) interior.Exit();
            onExit?.Invoke();
        }

        public Transform ExteriorExit => exteriorExit;
    }
}