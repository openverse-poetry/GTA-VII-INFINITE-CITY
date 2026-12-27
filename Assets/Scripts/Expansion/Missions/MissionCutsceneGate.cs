// MissionCutsceneGate: mission gameplay component for the Infinite City prototype.
using System;
using UnityEngine;

namespace InfiniteCity.Expansion.Missions
{
    [DisallowMultipleComponent]
    public sealed class MissionCutsceneGate : MonoBehaviour
    {
        [SerializeField] private float amplitude = 0.35;
        [SerializeField] private float frequency = 1.00;
        private Vector3 origin;
        private void Start(){ origin=transform.localPosition; }
        private void Update(){ transform.localPosition=origin+Vector3.up*(Mathf.Sin(Time.time*frequency)*amplitude); }
    }
}
