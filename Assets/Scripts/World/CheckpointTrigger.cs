using UnityEngine;

namespace InfiniteCity.World
{
    [RequireComponent(typeof(Collider))]
    public sealed class CheckpointTrigger : MonoBehaviour
    {
        [SerializeField] private CheckpointService service;
        [SerializeField] private bool oneShot;
        private bool activated;
        private void Reset() { GetComponent<Collider>().isTrigger = true; }
        private void OnTriggerEnter(Collider other)
        {
            if (activated || !other.CompareTag("Player") || !service) return;
            service.SetCheckpoint(transform);
            if (oneShot) activated = true;
        }
    }
}