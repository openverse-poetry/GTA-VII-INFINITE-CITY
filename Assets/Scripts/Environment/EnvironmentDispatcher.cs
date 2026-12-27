using System;
using UnityEngine;

namespace InfiniteCity.Environment
{
    [DisallowMultipleComponent]
    public sealed class EnvironmentDispatcher : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float capacity = 200f;
                [SerializeField] private float value;
                public float Value => value;
                public float Normalized => capacity <= 0f ? 0f : value / capacity;
                public event Action<float> Changed;
                public bool TryAdd(float amount){ if(amount < 0f || value + amount > capacity) return false; Set(value + amount); return true; }
                public float Remove(float amount){ float used = Mathf.Min(value, Mathf.Max(0f, amount)); Set(value - used); return used; }
                public void Set(float next){ value = Mathf.Clamp(next, 0f, capacity); Changed?.Invoke(value); }
    }
}
