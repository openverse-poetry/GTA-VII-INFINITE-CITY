using System;
using UnityEngine;

namespace InfiniteCity.Environment
{
    [DisallowMultipleComponent]
    public sealed class EnvironmentStatistics : MonoBehaviour
    {
        [SerializeField] private float interval = 0.30000000000000004f;
                private float elapsed;
                public event Action<float> Tick;
                private void Update(){ elapsed += Time.deltaTime; if(elapsed < interval) return; elapsed = 0f; Tick?.Invoke(Time.time); OnTick(Time.time); }
                protected virtual void OnTick(float time) { }
    }
}
