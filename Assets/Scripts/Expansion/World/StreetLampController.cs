// StreetLampController: city world systems component for the Infinite City prototype.
using System;
using UnityEngine;

namespace InfiniteCity.Expansion.World
{
    [DisallowMultipleComponent]
    public sealed class StreetLampController : MonoBehaviour
    {
        [SerializeField] private float targetValue = 80;
        [SerializeField] private float changeSpeed = 40f;
        [SerializeField] private float currentValue;
        public float CurrentValue => currentValue;
        private void Update(){ currentValue=Mathf.MoveTowards(currentValue,targetValue,changeSpeed*Time.deltaTime); OnValueChanged(currentValue); }
        public void SetTarget(float value){ targetValue=value; }
        protected virtual void OnValueChanged(float value){}
    }
}
