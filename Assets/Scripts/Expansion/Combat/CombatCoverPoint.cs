// CombatCoverPoint: combat gameplay component for the Infinite City prototype.
using System;
using UnityEngine;

namespace InfiniteCity.Expansion.Combat
{
    [DisallowMultipleComponent]
    public sealed class CombatCoverPoint : MonoBehaviour
    {
        [SerializeField] private string signal = "CombatCoverPoint";
        public event Action<string> Raised;
        private void OnEnable(){ Raise(); }
        public void Raise(){ Raised?.Invoke(signal); }
        public void Configure(string value){ if(!string.IsNullOrWhiteSpace(value))signal=value; }
    }
}
