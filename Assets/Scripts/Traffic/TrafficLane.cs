using System.Collections.Generic; using UnityEngine;
namespace InfiniteCity.Traffic {
 public sealed class TrafficLane:MonoBehaviour {
  [SerializeField] private Transform[] waypoints; [SerializeField] private bool loop=true; public int Count=>waypoints==null?0:waypoints.Length;
  public bool TryGetPoint(int index,out Vector3 point){point=default;if(waypoints==null||waypoints.Length==0)return false;if(loop)index=(index%waypoints.Length+waypoints.Length)%waypoints.Length;else if(index<0||index>=waypoints.Length)return false;if(waypoints[index]==null)return false;point=waypoints[index].position;return true;}
  public int FindNearest(Vector3 position){if(waypoints==null)return -1;int best=-1;float distance=float.PositiveInfinity;for(int i=0;i<waypoints.Length;i++){if(waypoints[i]==null)continue;float d=(waypoints[i].position-position).sqrMagnitude;if(d<distance){distance=d;best=i;}}return best;}
  private void OnDrawGizmos(){if(waypoints==null)return;for(int i=0;i<waypoints.Length;i++){if(waypoints[i]==null)continue;Gizmos.DrawSphere(waypoints[i].position,.2f);if(i+1<waypoints.Length&&waypoints[i+1]!=null)Gizmos.DrawLine(waypoints[i].position,waypoints[i+1].position);else if(loop&&waypoints.Length>1&&waypoints[0]!=null)Gizmos.DrawLine(waypoints[i].position,waypoints[0].position);}}
 }
}