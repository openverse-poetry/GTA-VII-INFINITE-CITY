using UnityEngine;

namespace InfiniteCity.Vehicles
{
    [RequireComponent(typeof(Collider))]
    public sealed class FuelStation : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float fuelPerSecond = 12f;
        [SerializeField] private KeyCode refuelKey = KeyCode.E;
        private VehicleFuelSystem vehicleInRange;
        private void Reset() { GetComponent<Collider>().isTrigger = true; }
        private void Update()
        {
            if (!vehicleInRange || !Input.GetKey(refuelKey)) return;
            vehicleInRange.Refuel(fuelPerSecond * Time.deltaTime);
        }
        private void OnTriggerEnter(Collider other)
        {
            VehicleFuelSystem found = other.GetComponentInParent<VehicleFuelSystem>();
            if (found) vehicleInRange = found;
        }
        private void OnTriggerExit(Collider other)
        {
            VehicleFuelSystem found = other.GetComponentInParent<VehicleFuelSystem>();
            if (found && found == vehicleInRange) vehicleInRange = null;
        }
    }
}