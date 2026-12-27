// EconomyItemStack: economy and inventory component for the Infinite City prototype.
using System;
using UnityEngine;

namespace InfiniteCity.Expansion.Economy
{
    [DisallowMultipleComponent]
    public sealed class EconomyItemStack : MonoBehaviour
    {
        [SerializeField] private string signal = "EconomyItemStack";
        public event Action<string> Raised;
        private void OnEnable(){ Raise(); }
        public void Raise(){ Raised?.Invoke(signal); }
        public void Configure(string value){ if(!string.IsNullOrWhiteSpace(value))signal=value; }
    }
}
