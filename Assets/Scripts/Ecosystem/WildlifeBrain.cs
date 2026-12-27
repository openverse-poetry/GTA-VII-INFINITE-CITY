using UnityEngine; using UnityEngine.AI;
namespace InfiniteCity.Ecosystem {
[RequireComponent(typeof(AnimalNeeds))]
public sealed class WildlifeBrain:MonoBehaviour {
[SerializeField] WildlifeSpecies species; [SerializeField] NavMeshAgent agent; [SerializeField] Transform[] habitatPoints;
[SerializeField] float decisionInterval=3,fleeMultiplier=1.6f;
float nextDecision; Transform player; AnimalNeeds needs;
void Awake(){needs=GetComponent<AnimalNeeds>();if(!agent)agent=GetComponent<NavMeshAgent>();var p=GameObject.FindGameObjectWithTag("Player");if(p)player=p.transform;if(agent&&species)agent.speed=species.moveSpeed;}
void Update(){
if(!species||!agent||!agent.enabled||!agent.isOnNavMesh)return;
if(player&&species.disposition==WildlifeDisposition.Skittish&&Vector3.Distance(transform.position,player.position)<species.fleeDistance){
Vector3 away=(transform.position-player.position).normalized;agent.speed=species.moveSpeed*fleeMultiplier;agent.SetDestination(transform.position+away*species.fleeDistance*2);needs.AddStress(Time.deltaTime*8);return;}
agent.speed=species.moveSpeed;if(Time.time<nextDecision)return;nextDecision=Time.time+decisionInterval+Random.Range(0,decisionInterval);
if(habitatPoints==null||habitatPoints.Length==0)return;var target=habitatPoints[Random.Range(0,habitatPoints.Length)];if(target)agent.SetDestination(target.position);
}}