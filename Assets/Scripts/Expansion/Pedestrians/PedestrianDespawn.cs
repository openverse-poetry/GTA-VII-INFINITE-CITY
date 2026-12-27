// PedestrianDespawn: pedestrian simulation component for the Infinite City prototype.
using System;
using UnityEngine;

namespace InfiniteCity.Expansion.Pedestrians
{
    [DisallowMultipleComponent]
    public sealed class PedestrianDespawn : MonoBehaviour
    {
        [SerializeField] private float targetValue = 30;
        [SerializeField] private float changeSpeed = 40f;
        [SerializeField] private float currentValue;
        public float CurrentValue => currentValue;
        private void Update(){ currentValue=Mathf.MoveTowards(currentValue,targetValue,changeSpeed*Time.deltaTime); OnValueChanged(currentValue); }
        public void SetTarget(float value){ targetValue=value; }
        protected virtual void OnValueChanged(float value){}
    }
}
