// PedestrianCrowdAnchor: pedestrian simulation component for the Infinite City prototype.
using System;
using UnityEngine;

namespace InfiniteCity.Expansion.Pedestrians
{
    [DisallowMultipleComponent]
    public sealed class PedestrianCrowdAnchor : MonoBehaviour
    {
        [SerializeField] private float maximum = 125;
        [SerializeField] private float current;
        public float Current => current;
        public bool IsEmpty => current<=0f;
        private void Awake(){ current=maximum; }
        public void Damage(float amount){ if(amount<=0f||IsEmpty)return; current=Mathf.Max(0f,current-amount); OnDamage(amount); if(IsEmpty)OnEmpty(); }
        protected virtual void OnDamage(float amount){}
        protected virtual void OnEmpty(){}
    }
}
