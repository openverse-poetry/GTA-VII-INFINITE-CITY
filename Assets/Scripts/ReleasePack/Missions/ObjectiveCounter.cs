using System;
using UnityEngine;

namespace InfiniteCity.Generated
{
    /// <summary>Bounded objective progress counter with reset and completion notifications.</summary>
    public sealed class ObjectiveCounter : MonoBehaviour
    {
        [SerializeField, Min(1)] private int required = 3;
        public int Count { get; private set; }
        public bool Complete => Count >= required;
        public event Action<int, int> Changed;
        public void Add(int amount = 1)
        {
            if (Complete || amount <= 0) return;
            Count = Mathf.Min(required, Count + amount);
            Changed?.Invoke(Count, required);
        }
        public void ResetCount() { Count = 0; Changed?.Invoke(Count, required); }
    }
}