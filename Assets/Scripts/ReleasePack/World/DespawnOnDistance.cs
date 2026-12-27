using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class DespawnOnDistance : MonoBehaviour { [SerializeField] Transform observer; [SerializeField] float distance=250; void Update(){if(observer&&(observer.position-transform.position).sqrMagnitude>distance*distance)Destroy(gameObject);} } }
