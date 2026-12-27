// PoliceSafehouseCheck: law enforcement systems component for the Infinite City prototype.
using System;
using UnityEngine;

namespace InfiniteCity.Expansion.Police
{
    [DisallowMultipleComponent]
    public sealed class PoliceSafehouseCheck : MonoBehaviour
    {
        [SerializeField] private string signal = "PoliceSafehouseCheck";
        public event Action<string> Raised;
        private void OnEnable(){ Raise(); }
        public void Raise(){ Raised?.Invoke(signal); }
        public void Configure(string value){ if(!string.IsNullOrWhiteSpace(value))signal=value; }
    }
}
