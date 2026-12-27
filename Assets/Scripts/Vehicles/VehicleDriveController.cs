using UnityEngine;
namespace InfiniteCity.Vehicles {
 [RequireComponent(typeof(Rigidbody))] public sealed class VehicleDriveController:MonoBehaviour {
  [SerializeField,Min(0)] private float acceleration=900f,steering=65f,brakeForce=1400f,maxSpeed=32f; [SerializeField] private Transform centerOfMass; private Rigidbody body;
  private void Awake(){body=GetComponent<Rigidbody>();if(centerOfMass!=null)body.centerOfMass=transform.InverseTransformPoint(centerOfMass.position);}
  private void FixedUpdate(){float throttle=Input.GetAxis("Vertical"),turn=Input.GetAxis("Horizontal");float speed=body.velocity.magnitude; if(throttle>0&&speed<maxSpeed)body.AddForce(transform.forward*(throttle*acceleration),ForceMode.Force);else if(throttle<0)body.AddForce(-transform.forward*(Mathf.Abs(throttle)*brakeForce),ForceMode.Force);if(speed>1f)body.MoveRotation(body.rotation*Quaternion.Euler(0,turn*steering*Time.fixedDeltaTime*Mathf.Sign(Vector3.Dot(body.velocity,transform.forward)),0));}
 }
}