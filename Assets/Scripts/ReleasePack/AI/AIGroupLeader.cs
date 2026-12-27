using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class AIGroupLeader : MonoBehaviour { [SerializeField] Transform[] members; public void SetDestination(Vector3 point){foreach(var m in members)if(m){var a=m.GetComponent<UnityEngine.AI.NavMeshAgent>();if(a)a.SetDestination(point);}} } }
