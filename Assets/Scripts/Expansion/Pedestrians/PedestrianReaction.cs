// PedestrianReaction: pedestrian simulation component for the Infinite City prototype.
using System;
using UnityEngine;

namespace InfiniteCity.Expansion.Pedestrians
{
    [DisallowMultipleComponent]
    public sealed class PedestrianReaction : MonoBehaviour
    {
        [SerializeField] private string signal = "PedestrianReaction";
        public event Action<string> Raised;
        private void OnEnable(){ Raise(); }
        public void Raise(){ Raised?.Invoke(signal); }
        public void Configure(string value){ if(!string.IsNullOrWhiteSpace(value))signal=value; }
    }
}
