using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class AISightLine : MonoBehaviour { [SerializeField] Transform eye; [SerializeField] LayerMask blockers; public bool Clear(Transform target){if(!target)return false;Vector3 origin=eye?eye.position:transform.position;Vector3 d=target.position-origin;return !Physics.Raycast(origin,d.normalized,d.magnitude,blockers);} } }
