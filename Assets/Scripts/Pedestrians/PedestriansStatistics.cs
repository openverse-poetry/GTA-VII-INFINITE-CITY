using System;
using UnityEngine;

namespace InfiniteCity.Pedestrians
{
    [DisallowMultipleComponent]
    public sealed class PedestriansStatistics : MonoBehaviour
    {
        [SerializeField] private float interval = 0.7000000000000001f;
                private float elapsed;
                public event Action<float> Tick;
                private void Update(){ elapsed += Time.deltaTime; if(elapsed < interval) return; elapsed = 0f; Tick?.Invoke(Time.time); OnTick(Time.time); }
                protected virtual void OnTick(float time) { }
    }
}
