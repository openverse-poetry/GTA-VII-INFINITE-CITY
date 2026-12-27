using UnityEngine;
using UnityEngine.Events;

namespace InfiniteCity.Interaction {
    public sealed class WorldInteractable : MonoBehaviour {
        [SerializeField] string prompt = "Interact";
        [SerializeField] float range = 3f;
        [SerializeField] UnityEvent onInteract;
        Transform player;
        public string Prompt => prompt;
        void Start() { var p = GameObject.FindGameObjectWithTag("Player"); if (p) player = p.transform; }
        void Update() {
            if (!player || !Input.GetKeyDown(KeyCode.F)) return;
            if (Vector3.Distance(player.position, transform.position) <= range) onInteract?.Invoke();
        }
    }
}