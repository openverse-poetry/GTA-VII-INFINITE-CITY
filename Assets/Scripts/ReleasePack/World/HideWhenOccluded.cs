using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class HideWhenOccluded : MonoBehaviour { [SerializeField] Renderer target; [SerializeField] Transform observer; [SerializeField] LayerMask mask; void Update(){if(!target||!observer)return;Vector3 d=transform.position-observer.position;bool blocked=Physics.Raycast(observer.position,d.normalized,d.magnitude,mask);target.enabled=!blocked;} } }
