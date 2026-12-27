using System;
using UnityEngine;

namespace InfiniteCity.Multiplayer
{
    [DisallowMultipleComponent]
    public sealed class MultiplayerCoordinator : MonoBehaviour
    {
        [SerializeField] private float radius = 15f;
                [SerializeField] private LayerMask layers = ~0;
                private readonly Collider[] buffer = new Collider[32];
                public event Action<Collider> Found;
                public int Scan(){ int count = Physics.OverlapSphereNonAlloc(transform.position, radius, buffer, layers); for(int i=0;i<count;i++){ if(buffer[i] != null) Found?.Invoke(buffer[i]); } return count; }
                private void FixedUpdate(){ Scan(); }
                private void OnDrawGizmosSelected(){ Gizmos.DrawWireSphere(transform.position, radius); }
    }
}
