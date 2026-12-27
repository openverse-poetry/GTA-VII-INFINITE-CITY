using System;
using UnityEngine;

namespace InfiniteCity.Vehicles
{
    /// <summary>Fuel consumption, engine state and refuelling for drivable vehicles.</summary>
    [DisallowMultipleComponent]
    public sealed class VehicleFuelSystem : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float tankCapacity = 65f;
        [SerializeField, Min(0f)] private float consumptionPerSecond = .012f;
        [SerializeField, Range(0f, 1f)] private float startingFuel = 1f;
        [SerializeField] private Rigidbody vehicleBody;
        public float Fuel { get; private set; }
        public float Capacity => tankCapacity;
        public bool HasFuel => Fuel > .01f;
        public bool EngineRunning { get; private set; }
        public event Action<float, float> FuelChanged;
        public event Action<bool> EngineStateChanged;

        private void Awake()
        {
            if (!vehicleBody) vehicleBody = GetComponent<Rigidbody>();
            Fuel = tankCapacity * startingFuel;
        }
        private void Update()
        {
            if (!EngineRunning || !HasFuel || !vehicleBody) return;
            float load = Mathf.Clamp01(vehicleBody.velocity.magnitude / 35f);
            Consume(consumptionPerSecond * (0.25f + load) * Time.deltaTime);
            if (!HasFuel) SetEngine(false);
        }
        public bool SetEngine(bool running)
        {
            if (running && !HasFuel) return false;
            if (EngineRunning == running) return true;
            EngineRunning = running;
            EngineStateChanged?.Invoke(EngineRunning);
            return true;
        }
        public float Refuel(float amount)
        {
            if (amount <= 0f) return 0f;
            float accepted = Mathf.Min(amount, tankCapacity - Fuel);
            Fuel += accepted;
            if (accepted > 0f) FuelChanged?.Invoke(Fuel, tankCapacity);
            return accepted;
        }
        private void Consume(float amount)
        {
            float consumed = Mathf.Min(Fuel, amount);
            if (consumed <= 0f) return;
            Fuel -= consumed;
            FuelChanged?.Invoke(Fuel, tankCapacity);
        }
    }
}