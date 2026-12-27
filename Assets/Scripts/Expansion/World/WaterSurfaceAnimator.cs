// WaterSurfaceAnimator: city world systems component for the Infinite City prototype.
using System;
using UnityEngine;

namespace InfiniteCity.Expansion.World
{
    [DisallowMultipleComponent]
    public sealed class WaterSurfaceAnimator : MonoBehaviour
    {
        [SerializeField] private string signal = "WaterSurfaceAnimator";
        public event Action<string> Raised;
        private void OnEnable(){ Raise(); }
        public void Raise(){ Raised?.Invoke(signal); }
        public void Configure(string value){ if(!string.IsNullOrWhiteSpace(value))signal=value; }
    }
}
