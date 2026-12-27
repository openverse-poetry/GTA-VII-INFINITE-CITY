// PlayerCold: player controller systems component for the Infinite City prototype.
using System;
using UnityEngine;

namespace InfiniteCity.Expansion.Player
{
    [DisallowMultipleComponent]
    public sealed class PlayerCold : MonoBehaviour
    {
        [SerializeField] private string signal = "PlayerCold";
        public event Action<string> Raised;
        private void OnEnable(){ Raise(); }
        public void Raise(){ Raised?.Invoke(signal); }
        public void Configure(string value){ if(!string.IsNullOrWhiteSpace(value))signal=value; }
    }
}
