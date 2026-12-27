using UnityEngine;
namespace InfiniteCity.Traffic {
 [RequireComponent(typeof(Rigidbody))] public sealed class TrafficVehicleAgent:MonoBehaviour {
  [SerializeField] private TrafficLane lane; [SerializeField,Min(.1f)] private float speed=8; [SerializeField,Min(.1f)] private float waypointRadius=2; [SerializeField] private LayerMask obstacleMask; private Rigidbody body; private int index;
  private void Awake(){body=GetComponent<Rigidbody>();if(lane!=null)index=lane.FindNearest(transform.position);}
  private void FixedUpdate(){if(lane==null||!lane.TryGetPoint(index,out var point))return;Vector3 delta=point-transform.position;delta.y=0;if(delta.magnitude<waypointRadius){index++;if(index>=lane.Count)index=0;return;}if(Physics.SphereCast(transform.position+.5f*Vector3.up,.8f,transform.forward, out _,4f,obstacleMask))return;Quaternion look=Quaternion.LookRotation(delta.normalized);body.MoveRotation(Quaternion.Slerp(body.rotation,look,4f*Time.fixedDeltaTime));body.MovePosition(body.position+transform.forward*speed*Time.fixedDeltaTime);}
 }
}