using UnityEngine;

namespace InfiniteCity.Vehicles {
    [RequireComponent(typeof(Rigidbody))]
    public sealed class ArcadeVehicle : MonoBehaviour {
        [SerializeField] WheelCollider[] wheels;
        [SerializeField] Transform[] wheelMeshes;
        [SerializeField] float motorTorque = 1500f, maxSteerAngle = 30f, brakeTorque = 2800f;
        [SerializeField] float maxSpeedKph = 190f;
        Rigidbody body; bool playerControlled;
        public float SpeedKph => body ? body.velocity.magnitude * 3.6f : 0f;
        void Awake() { body = GetComponent<Rigidbody>(); body.centerOfMass += Vector3.down * .45f; }
        void Update() {
            if (Input.GetKeyDown(KeyCode.E)) playerControlled = !playerControlled;
            UpdateWheelVisuals();
        }
        void FixedUpdate() {
            float throttle = playerControlled ? Input.GetAxis("Vertical") : 0f;
            float steer = playerControlled ? Input.GetAxis("Horizontal") : 0f;
            bool braking = playerControlled && Input.GetKey(KeyCode.Space);
            float torque = SpeedKph < maxSpeedKph ? throttle * motorTorque : 0f;
            foreach (var wheel in wheels) {
                if (!wheel) continue;
                wheel.motorTorque = torque;
                wheel.brakeTorque = braking ? brakeTorque : 0f;
                if (wheel.transform.localPosition.z > 0f) wheel.steerAngle = steer * maxSteerAngle;
            }
        }
        void UpdateWheelVisuals() {
            for (int i=0; i<wheels.Length && i<wheelMeshes.Length; i++) {
                if (!wheels[i] || !wheelMeshes[i]) continue;
                wheels[i].GetWorldPose(out var pos, out var rot);
                wheelMeshes[i].SetPositionAndRotation(pos, rot);
            }
        }
        public void SetPlayerControl(bool enabled) { playerControlled = enabled; }
    }
}