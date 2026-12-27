// VehicleSpeedLimiter: vehicle systems component for the Infinite City prototype.
using System;
using UnityEngine;

namespace InfiniteCity.Expansion.Vehicles
{
    [DisallowMultipleComponent]
    public sealed class VehicleSpeedLimiter : MonoBehaviour
    {
        [SerializeField] private string signal = "VehicleSpeedLimiter";
        public event Action<string> Raised;
        private void OnEnable(){ Raise(); }
        public void Raise(){ Raised?.Invoke(signal); }
        public void Configure(string value){ if(!string.IsNullOrWhiteSpace(value))signal=value; }
    }
}
