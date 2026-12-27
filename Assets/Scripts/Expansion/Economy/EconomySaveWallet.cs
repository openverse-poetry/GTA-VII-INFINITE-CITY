// EconomySaveWallet: economy and inventory component for the Infinite City prototype.
using System;
using UnityEngine;

namespace InfiniteCity.Expansion.Economy
{
    [DisallowMultipleComponent]
    public sealed class EconomySaveWallet : MonoBehaviour
    {
        [SerializeField] private string signal = "EconomySaveWallet";
        public event Action<string> Raised;
        private void OnEnable(){ Raise(); }
        public void Raise(){ Raised?.Invoke(signal); }
        public void Configure(string value){ if(!string.IsNullOrWhiteSpace(value))signal=value; }
    }
}
