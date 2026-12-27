using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class AIRandomWander : MonoBehaviour { [SerializeField] UnityEngine.AI.NavMeshAgent agent; [SerializeField] float radius=15,interval=4; float next; void Update(){if(!agent||Time.time<next)return;next=Time.time+interval;if(UnityEngine.AI.NavMesh.SamplePosition(transform.position+Random.insideUnitSphere*radius,out var hit,radius,agent.areaMask))agent.SetDestination(hit.position);} } }
