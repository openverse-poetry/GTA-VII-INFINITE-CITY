// CombatAimAssist: combat gameplay component for the Infinite City prototype.
using System;
using UnityEngine;

namespace InfiniteCity.Expansion.Combat
{
    [DisallowMultipleComponent]
    public sealed class CombatAimAssist : MonoBehaviour
    {
        [SerializeField] private string signal = "CombatAimAssist";
        public event Action<string> Raised;
        private void OnEnable(){ Raise(); }
        public void Raise(){ Raised?.Invoke(signal); }
        public void Configure(string value){ if(!string.IsNullOrWhiteSpace(value))signal=value; }
    }
}
