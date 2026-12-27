using UnityEngine; using UnityEngine.AI;
namespace InfiniteCity.AI {
 [RequireComponent(typeof(NavMeshAgent))] public sealed class PatrolAgent:MonoBehaviour {
  [SerializeField] private Transform[] points; [SerializeField,Min(.1f)] private float waitAtPoint=2; private NavMeshAgent agent; private int index; private float waitUntil;
  private void Awake(){agent=GetComponent<NavMeshAgent>();}
  private void Start(){GoNext();}
  private void Update(){if(agent.pathPending||agent.remainingDistance>agent.stoppingDistance)return;if(Time.time<waitUntil)return;waitUntil=Time.time+waitAtPoint;GoNext();}
  private void GoNext(){if(points==null||points.Length==0)return;for(int i=0;i<points.Length;i++){index=(index+1)%points.Length;if(points[index]!=null){agent.SetDestination(points[index].position);return;}}}
 }
}