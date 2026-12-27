// EconomyRewardStreak: economy and inventory component for the Infinite City prototype.
using System;
using UnityEngine;

namespace InfiniteCity.Expansion.Economy
{
    [DisallowMultipleComponent]
    public sealed class EconomyRewardStreak : MonoBehaviour
    {
        [SerializeField] private float amplitude = 0.25;
        [SerializeField] private float frequency = 1.00;
        private Vector3 origin;
        private void Start(){ origin=transform.localPosition; }
        private void Update(){ transform.localPosition=origin+Vector3.up*(Mathf.Sin(Time.time*frequency)*amplitude); }
    }
}
