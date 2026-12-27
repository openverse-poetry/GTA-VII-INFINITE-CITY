using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class AIFollowTarget : MonoBehaviour { [SerializeField] Transform target; [SerializeField] float speed=3,stop=2; void Update(){if(!target)return;Vector3 d=target.position-transform.position;if(d.magnitude>stop)transform.position+=d.normalized*speed*Time.deltaTime;} public void SetTarget(Transform t){target=t;} } }
