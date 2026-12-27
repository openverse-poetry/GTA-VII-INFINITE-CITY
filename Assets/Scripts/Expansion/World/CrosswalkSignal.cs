// CrosswalkSignal: city world systems component for the Infinite City prototype.
using System;
using UnityEngine;

namespace InfiniteCity.Expansion.World
{
    [DisallowMultipleComponent]
    public sealed class CrosswalkSignal : MonoBehaviour
    {
        [SerializeField] private float amplitude = 0.15;
        [SerializeField] private float frequency = 1.00;
        private Vector3 origin;
        private void Start(){ origin=transform.localPosition; }
        private void Update(){ transform.localPosition=origin+Vector3.up*(Mathf.Sin(Time.time*frequency)*amplitude); }
    }
}
