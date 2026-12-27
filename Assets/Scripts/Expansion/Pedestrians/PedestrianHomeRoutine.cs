// PedestrianHomeRoutine: pedestrian simulation component for the Infinite City prototype.
using System;
using UnityEngine;

namespace InfiniteCity.Expansion.Pedestrians
{
    [DisallowMultipleComponent]
    public sealed class PedestrianHomeRoutine : MonoBehaviour
    {
        [SerializeField] private float radius = 5;
        [SerializeField] private LayerMask layers = ~0;
        private readonly Collider[] results = new Collider[24];
        public int Scan(){ return Physics.OverlapSphereNonAlloc(transform.position,radius,results,layers); }
        private void Update(){ int count=Scan(); for(int n=0;n<count;n++){ if(results[n]!=null) OnDetected(results[n]); } }
        protected virtual void OnDetected(Collider target){}
    }
}
