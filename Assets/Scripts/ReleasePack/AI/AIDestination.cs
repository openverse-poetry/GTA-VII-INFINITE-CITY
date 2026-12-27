using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class AIDestination : MonoBehaviour { [SerializeField] UnityEngine.AI.NavMeshAgent agent; public void SetDestination(Transform t){if(agent&&t)agent.SetDestination(t.position);} public void Stop(){if(agent)agent.isStopped=true;} public void Resume(){if(agent)agent.isStopped=false;} } }
