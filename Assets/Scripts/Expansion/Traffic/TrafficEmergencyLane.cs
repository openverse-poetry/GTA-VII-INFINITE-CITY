// TrafficEmergencyLane: traffic simulation component for the Infinite City prototype.
using System;
using UnityEngine;

namespace InfiniteCity.Expansion.Traffic
{
    [DisallowMultipleComponent]
    public sealed class TrafficEmergencyLane : MonoBehaviour
    {
        [SerializeField] private float amplitude = 0.30;
        [SerializeField] private float frequency = 1.00;
        private Vector3 origin;
        private void Start(){ origin=transform.localPosition; }
        private void Update(){ transform.localPosition=origin+Vector3.up*(Mathf.Sin(Time.time*frequency)*amplitude); }
    }
}
