using UnityEngine;
namespace InfiniteCity.Environment {
 [RequireComponent(typeof(Collider))] public sealed class WaterVolume:MonoBehaviour {
  [SerializeField,Range(0,1)] private float buoyancy=.8f; [SerializeField,Min(0)] private float drag=2;
  private void Reset(){GetComponent<Collider>().isTrigger=true;}
  private void OnTriggerStay(Collider other){var body=other.attachedRigidbody;if(body==null)return;float depth=GetComponent<Collider>().bounds.max.y-body.worldCenterOfMass.y;if(depth>0){body.AddForce(Vector3.up*Physics.gravity.magnitude*buoyancy,ForceMode.Acceleration);body.AddForce(-body.velocity*drag*Time.fixedDeltaTime,ForceMode.Acceleration);}}
 }
}