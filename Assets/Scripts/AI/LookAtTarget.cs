using UnityEngine;
namespace InfiniteCity.AI {
 public sealed class LookAtTarget:MonoBehaviour {
  [SerializeField] private Transform target; [SerializeField] private Transform head; [SerializeField,Min(0)] private float speed=5; [SerializeField,Range(0,180)] private float maxAngle=100;
  private void LateUpdate(){if(target==null||head==null)return;Vector3 direction=target.position-head.position;if(Vector3.Angle(head.forward,direction)>maxAngle)return;Quaternion desired=Quaternion.LookRotation(direction.normalized,Vector3.up);head.rotation=Quaternion.Slerp(head.rotation,desired,speed*Time.deltaTime);}
 }
}