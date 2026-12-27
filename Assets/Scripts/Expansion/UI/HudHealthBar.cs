// HudHealthBar: HUD and interface component for the Infinite City prototype.
using System;
using UnityEngine;

namespace InfiniteCity.Expansion.UI
{
    [DisallowMultipleComponent]
    public sealed class HudHealthBar : MonoBehaviour
    {
        [SerializeField] private string signal = "HudHealthBar";
        public event Action<string> Raised;
        private void OnEnable(){ Raise(); }
        public void Raise(){ Raised?.Invoke(signal); }
        public void Configure(string value){ if(!string.IsNullOrWhiteSpace(value))signal=value; }
    }
}
