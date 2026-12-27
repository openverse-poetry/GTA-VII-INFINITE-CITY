using System.Collections.Generic; using UnityEngine;
namespace InfiniteCity.AI {
 public sealed class PerceptionSensor:MonoBehaviour {
  [SerializeField,Min(0)] private float radius=15; [SerializeField,Range(0,360)] private float fieldOfView=120; [SerializeField] private LayerMask targetMask,obstacleMask; private readonly Collider[] hits=new Collider[64];
  public IReadOnlyList<Collider> Scan(){var found=new List<Collider>();int count=Physics.OverlapSphereNonAlloc(transform.position,radius,hits,targetMask);for(int i=0;i<count;i++){var h=hits[i];if(h==null)continue;Vector3 dir=h.bounds.center-transform.position;if(Vector3.Angle(transform.forward,dir)>fieldOfView*.5f)continue;if(Physics.Raycast(transform.position,dir.normalized,dir.magnitude,obstacleMask))continue;found.Add(h);}return found;}
  private void OnDrawGizmosSelected(){Gizmos.DrawWireSphere(transform.position,radius);}
 }
}