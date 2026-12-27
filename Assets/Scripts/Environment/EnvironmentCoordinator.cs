using System;
using UnityEngine;

namespace InfiniteCity.Environment
{
    [DisallowMultipleComponent]
    public sealed class EnvironmentCoordinator : MonoBehaviour
    {
        [SerializeField] private float maximum = 200f;
                [SerializeField] private float current;
                public float Current => current;
                public bool IsEmpty => current <= 0f;
                public event Action<float> Changed;
                public event Action Depleted;
                private void Awake(){ current = maximum; }
                public void Apply(float amount){ if(amount <= 0f || IsEmpty) return; current = Mathf.Max(0f, current - amount); Changed?.Invoke(current); if(IsEmpty) Depleted?.Invoke(); }
                public void Restore(float amount){ if(amount <= 0f) return; current = Mathf.Min(maximum, current + amount); Changed?.Invoke(current); }
    }
}
