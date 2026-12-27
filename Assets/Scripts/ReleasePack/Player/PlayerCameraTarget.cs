using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class PlayerCameraTarget : MonoBehaviour { [SerializeField] Transform target; [SerializeField] Vector3 offset; void LateUpdate(){if(target)transform.position=target.position+offset;} } }
