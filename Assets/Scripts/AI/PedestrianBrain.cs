using UnityEngine;
using UnityEngine.AI;

namespace InfiniteCity.AI {
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class PedestrianBrain : MonoBehaviour {
        [SerializeField] Transform[] route;
        [SerializeField] float waitAtNode = 1.5f, panicRadius = 12f;
        NavMeshAgent agent; Transform player; int node; float wait;
        enum State { Walking, Waiting, Fleeing }
        State state = State.Walking;
        void Awake() { agent = GetComponent<NavMeshAgent>(); }
        void Start() {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p) player = p.transform;
            GoNext();
        }
        void Update() {
            if (player && Vector3.Distance(transform.position, player.position) < panicRadius) {
                state = State.Fleeing;
                Vector3 away = (transform.position - player.position).normalized;
                agent.SetDestination(transform.position + away * 22f);
                return;
            }
            if (state == State.Fleeing) { state = State.Walking; GoNext(); }
            if (state == State.Waiting) {
                wait -= Time.deltaTime;
                if (wait <= 0f) { state = State.Walking; GoNext(); }
            } else if (state == State.Walking && !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + .15f) {
                state = State.Waiting; wait = waitAtNode;
            }
        }
        void GoNext() {
            if (route == null || route.Length == 0) return;
            node = (node + 1) % route.Length;
            if (route[node]) agent.SetDestination(route[node].position);
        }
    }
}