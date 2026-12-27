using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class AIAnimatorSpeed : MonoBehaviour { [SerializeField] Animator animator; [SerializeField] UnityEngine.AI.NavMeshAgent agent; [SerializeField] string parameter="Speed"; void Update(){if(animator&&agent)animator.SetFloat(parameter,agent.velocity.magnitude);} } }
