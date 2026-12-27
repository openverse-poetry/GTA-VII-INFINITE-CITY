// VehicleNitro: vehicle systems component for the Infinite City prototype.
using System;
using UnityEngine;

namespace InfiniteCity.Expansion.Vehicles
{
    [DisallowMultipleComponent]
    public sealed class VehicleNitro : MonoBehaviour
    {
        [SerializeField] private float interval = 9;
        [SerializeField] private bool repeat = true;
        private float elapsed;
        public float Progress => interval<=0f ? 1f : Mathf.Clamp01(elapsed/interval);
        private void Update(){ elapsed+=Time.deltaTime; if(elapsed>=interval){ OnElapsed(); if(repeat) elapsed=0f; else enabled=false; } }
        protected virtual void OnElapsed(){}
    }
}
