// MissionBranch: mission gameplay component for the Infinite City prototype.
using System;
using UnityEngine;

namespace InfiniteCity.Expansion.Missions
{
    [DisallowMultipleComponent]
    public sealed class MissionBranch : MonoBehaviour
    {
        [SerializeField] private string signal = "MissionBranch";
        public event Action<string> Raised;
        private void OnEnable(){ Raise(); }
        public void Raise(){ Raised?.Invoke(signal); }
        public void Configure(string value){ if(!string.IsNullOrWhiteSpace(value))signal=value; }
    }
}
