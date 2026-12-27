// PedestrianFollowPlayer: pedestrian simulation component for the Infinite City prototype.
using System;
using UnityEngine;

namespace InfiniteCity.Expansion.Pedestrians
{
    [DisallowMultipleComponent]
    public sealed class PedestrianFollowPlayer : MonoBehaviour
    {
        [SerializeField] private float capacity = 250;
        [SerializeField] private float value;
        public float Value => value;
        public float Add(float amount){ value=Mathf.Clamp(value+Mathf.Max(0f,amount),0f,capacity); OnChanged(value); return value; }
        public float Take(float amount){ float used=Mathf.Min(value,Mathf.Max(0f,amount)); value-=used; OnChanged(value); return used; }
        protected virtual void OnChanged(float current){}
    }
}
