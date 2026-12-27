using UnityEngine;
namespace InfiniteCity.Police {
 public sealed class PolicePatrolRoute:MonoBehaviour {
  [SerializeField] private Transform[] stops; [SerializeField] private bool loop=true; public int Length=>stops?.Length??0;
  public Transform GetStop(int index){if(stops==null||stops.Length==0)return null;if(loop)index=(index%stops.Length+stops.Length)%stops.Length;else index=Mathf.Clamp(index,0,stops.Length-1);return stops[index];}
  private void OnDrawGizmos(){if(stops==null)return;Gizmos.color=Color.blue;for(int i=0;i<stops.Length;i++){if(stops[i]==null)continue;Gizmos.DrawSphere(stops[i].position,.3f);if(i+1<stops.Length&&stops[i+1]!=null)Gizmos.DrawLine(stops[i].position,stops[i+1].position);}}
 }
}