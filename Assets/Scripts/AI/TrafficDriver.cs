using UnityEngine;

namespace InfiniteCity.AI {
    public sealed class TrafficDriver : MonoBehaviour {
        [SerializeField] Transform[] laneNodes;
        [SerializeField] float cruiseSpeed = 10f, turnRate = 3f, stopDistance = 5f;
        [SerializeField] LayerMask obstacleMask;
        int target;
        void Start() { if (laneNodes != null && laneNodes.Length > 0) transform.position = laneNodes[0].position; }
        void Update() {
            if (laneNodes == null || laneNodes.Length == 0) return;
            Transform point = laneNodes[target];
            if (!point) { Advance(); return; }
            Vector3 delta = point.position - transform.position; delta.y = 0f;
            if (delta.magnitude < 2f) { Advance(); return; }
            bool blocked = Physics.SphereCast(transform.position + Vector3.up*.6f, .65f, transform.forward, out _, stopDistance, obstacleMask);
            if (blocked) return;
            Quaternion look = Quaternion.LookRotation(delta.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, turnRate * Time.deltaTime);
            transform.position += transform.forward * cruiseSpeed * Time.deltaTime;
        }
        void Advance() { target = (target + 1) % laneNodes.Length; }
    }
}